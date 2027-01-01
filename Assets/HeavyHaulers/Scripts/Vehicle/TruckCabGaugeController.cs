using UnityEngine;

namespace HeavyHaulers.Vehicle
{
    /// <summary>
    /// Drives physical cab dashboard gauges (speedometer, tachometer, fuel,
    /// steering wheel rotation, and warning indicators) from TruckVehicleController.
    /// Designed to be lightweight and mobile-friendly.
    /// </summary>
    public sealed class TruckCabGaugeController : MonoBehaviour
    {
        [Header("Data Source")]
        [SerializeField] private TruckVehicleController vehicle;

        [Header("Needles (rotated around local Z axis)")]
        [SerializeField] private Transform speedNeedle;
        [SerializeField] private Transform rpmNeedle;
        [SerializeField] private Transform fuelNeedle;

        [Header("Steering Wheel Visual")]
        [SerializeField] private Transform steeringWheel;
        [SerializeField] private float maxSteeringWheelAngle = 450f;

        [Header("Gauge Calibration")]
        [SerializeField] private float maxSpeedKph = 120f;
        [SerializeField] private float maxRpm = 3500f;
        [SerializeField] private float minNeedleAngle = 125f;
        [SerializeField] private float maxNeedleAngle = -125f;
        [SerializeField] private float needleSmoothing = 10f;

        [Header("Optional Warning Indicator")]
        [SerializeField] private Renderer dumpRaisedWarningRenderer;
        [SerializeField] private Color warningOffColor = new Color(0.15f, 0.15f, 0.15f, 1f);
        [SerializeField] private Color warningOnColor = new Color(0.95f, 0.25f, 0.08f, 1f);

        private float currentSpeedAngle;
        private float currentRpmAngle;
        private float currentFuelAngle;
        private float currentSteerAngle;
        private MaterialPropertyBlock warningBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        public void Configure(
            TruckVehicleController sourceVehicle,
            Transform speedNeedleTransform,
            Transform rpmNeedleTransform,
            Transform fuelNeedleTransform,
            Transform steeringWheelTransform,
            Renderer warningRenderer = null)
        {
            vehicle = sourceVehicle;
            speedNeedle = speedNeedleTransform;
            rpmNeedle = rpmNeedleTransform;
            fuelNeedle = fuelNeedleTransform;
            steeringWheel = steeringWheelTransform;
            dumpRaisedWarningRenderer = warningRenderer;
        }

        private void Awake()
        {
            if (vehicle == null)
                vehicle = GetComponentInParent<TruckVehicleController>();

            currentSpeedAngle = minNeedleAngle;
            currentRpmAngle = minNeedleAngle;
            currentFuelAngle = minNeedleAngle;
        }

        private void LateUpdate()
        {
            if (vehicle == null)
                return;

            float dt = Mathf.Clamp(Time.deltaTime, 0f, 0.1f);
            float t = 1f - Mathf.Exp(-needleSmoothing * dt);

            float speed01 = maxSpeedKph > 0.01f ? Mathf.Clamp01(vehicle.SpeedKph / maxSpeedKph) : 0f;
            float rpm01 = maxRpm > 0.01f ? Mathf.Clamp01(vehicle.EngineRpm / maxRpm) : 0f;
            float fuel01 = Mathf.Clamp01(vehicle.FuelLevel01);

            currentSpeedAngle = Mathf.Lerp(currentSpeedAngle, Mathf.Lerp(minNeedleAngle, maxNeedleAngle, speed01), t);
            currentRpmAngle = Mathf.Lerp(currentRpmAngle, Mathf.Lerp(minNeedleAngle, maxNeedleAngle, rpm01), t);
            currentFuelAngle = Mathf.Lerp(currentFuelAngle, Mathf.Lerp(minNeedleAngle, maxNeedleAngle, fuel01), t);

            if (speedNeedle != null)
                speedNeedle.localRotation = Quaternion.Euler(0f, 0f, currentSpeedAngle);

            if (rpmNeedle != null)
                rpmNeedle.localRotation = Quaternion.Euler(0f, 0f, currentRpmAngle);

            if (fuelNeedle != null)
                fuelNeedle.localRotation = Quaternion.Euler(0f, 0f, currentFuelAngle);

            if (steeringWheel != null)
            {
                float steerInput = Mathf.Clamp(Input.GetAxis("Horizontal"), -1f, 1f);
                float targetSteer = -steerInput * maxSteeringWheelAngle;
                currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteer, t);
                steeringWheel.localRotation = Quaternion.Euler(0f, 0f, currentSteerAngle);
            }

            if (dumpRaisedWarningRenderer != null)
            {
                if (warningBlock == null)
                    warningBlock = new MaterialPropertyBlock();

                Color c = vehicle.IsDumpBodyGearLocked ? warningOnColor : warningOffColor;
                dumpRaisedWarningRenderer.GetPropertyBlock(warningBlock);
                warningBlock.SetColor(BaseColorId, c);
                warningBlock.SetColor(ColorId, c);
                dumpRaisedWarningRenderer.SetPropertyBlock(warningBlock);
            }
        }
    }
}
