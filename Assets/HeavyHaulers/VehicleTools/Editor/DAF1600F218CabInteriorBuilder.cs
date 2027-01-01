using HeavyHaulers.Vehicle;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds a lightweight, mobile-friendly procedural cab interior and working
/// dashboard gauge cluster for the DAF 1600 F218 prefab without modifying the
/// original 24 OBJ source files or vehicle physics calibration.
/// </summary>
public static class DAF1600F218CabInteriorBuilder
{
    private const string PrefabPath = "Assets/HeavyHaulers/Vehicles/DAF1600F218/Prefabs/DAF_1600_F218.prefab";
    private const string InteriorRootName = "DAF_CabInterior_Runtime";

    [MenuItem("Heavy Haulers/Vehicle Tools/Add DAF Cab Interior & Gauges")]
    public static void BuildInteriorOnDafPrefab()
    {
        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
        if (prefabRoot == null)
        {
            EditorUtility.DisplayDialog(
                "DAF Cab Interior",
                "Could not load DAF prefab at:\n" + PrefabPath,
                "OK");
            return;
        }

        try
        {
            Transform existing = prefabRoot.transform.Find(InteriorRootName);
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            GameObject interiorRoot = new GameObject(InteriorRootName);
            interiorRoot.transform.SetParent(prefabRoot.transform, false);
            // Approximate cab interior anchor in truck-local space (+Z forward, +Y up).
            // Adjust in Unity Editor once the imported OBJ cab bounds are visually inspected.
            interiorRoot.transform.localPosition = new Vector3(0f, 1.55f, 1.35f);
            interiorRoot.transform.localRotation = Quaternion.identity;

            Material darkPlastic = CreateOrLoadColorMaterial("DAF_Interior_DarkPlastic", new Color(0.09f, 0.09f, 0.10f, 1f), 0.15f);
            Material seatFabric = CreateOrLoadColorMaterial("DAF_Interior_SeatFabric", new Color(0.20f, 0.19f, 0.18f, 1f), 0.08f);
            Material dialFace = CreateOrLoadColorMaterial("DAF_Interior_DialFace", new Color(0.06f, 0.07f, 0.08f, 1f), 0.35f);
            Material needleRed = CreateOrLoadColorMaterial("DAF_Interior_NeedleRed", new Color(0.92f, 0.18f, 0.08f, 1f), 0.4f);
            Material warningOff = CreateOrLoadColorMaterial("DAF_Interior_WarningLamp", new Color(0.20f, 0.12f, 0.10f, 1f), 0.5f);

            // Cab floor
            CreatePrimitivePart("CabFloor", PrimitiveType.Cube, interiorRoot.transform,
                new Vector3(0f, -0.35f, 0f), new Vector3(1.85f, 0.06f, 1.25f), darkPlastic);

            // Dashboard console
            CreatePrimitivePart("DashboardConsole", PrimitiveType.Cube, interiorRoot.transform,
                new Vector3(0f, 0.22f, 0.48f), new Vector3(1.80f, 0.32f, 0.34f), darkPlastic);

            // Driver and passenger seats (provisional left-hand drive layout)
            BuildSeat("DriverSeat", interiorRoot.transform, new Vector3(-0.48f, -0.10f, -0.18f), seatFabric);
            BuildSeat("PassengerSeat", interiorRoot.transform, new Vector3(0.48f, -0.10f, -0.18f), seatFabric);

            // Steering column and rotating wheel visual
            Transform steeringHub = new GameObject("SteeringWheelPivot").transform;
            steeringHub.SetParent(interiorRoot.transform, false);
            steeringHub.localPosition = new Vector3(-0.48f, 0.26f, 0.24f);
            steeringHub.localRotation = Quaternion.Euler(26f, 0f, 0f);

            CreatePrimitivePart("SteeringHub", PrimitiveType.Cylinder, steeringHub,
                Vector3.zero, new Vector3(0.11f, 0.03f, 0.11f), darkPlastic)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            CreatePrimitivePart("SteeringRimTop", PrimitiveType.Cube, steeringHub,
                new Vector3(0f, 0.19f, 0f), new Vector3(0.26f, 0.035f, 0.035f), darkPlastic);
            CreatePrimitivePart("SteeringRimBottom", PrimitiveType.Cube, steeringHub,
                new Vector3(0f, -0.19f, 0f), new Vector3(0.26f, 0.035f, 0.035f), darkPlastic);
            CreatePrimitivePart("SteeringRimLeft", PrimitiveType.Cube, steeringHub,
                new Vector3(-0.19f, 0f, 0f), new Vector3(0.035f, 0.26f, 0.035f), darkPlastic);
            CreatePrimitivePart("SteeringRimRight", PrimitiveType.Cube, steeringHub,
                new Vector3(0.19f, 0f, 0f), new Vector3(0.035f, 0.26f, 0.035f), darkPlastic);

            // Instrument cluster with three live gauges
            Transform cluster = new GameObject("InstrumentCluster").transform;
            cluster.SetParent(interiorRoot.transform, false);
            cluster.localPosition = new Vector3(-0.48f, 0.42f, 0.36f);
            cluster.localRotation = Quaternion.Euler(14f, 0f, 0f);

            CreatePrimitivePart("ClusterHousing", PrimitiveType.Cube, cluster,
                new Vector3(0f, 0f, 0.02f), new Vector3(0.46f, 0.14f, 0.04f), darkPlastic);

            Transform speedNeedle = BuildGauge("SpeedGauge", cluster, new Vector3(-0.14f, 0f, 0f), 0.055f, dialFace, needleRed);
            Transform rpmNeedle = BuildGauge("RpmGauge", cluster, new Vector3(0f, 0f, 0f), 0.055f, dialFace, needleRed);
            Transform fuelNeedle = BuildGauge("FuelGauge", cluster, new Vector3(0.14f, 0f, 0f), 0.042f, dialFace, needleRed);

            // Dump-body raised warning indicator lamp
            GameObject warningLamp = CreatePrimitivePart("DumpRaisedWarningLamp", PrimitiveType.Sphere, cluster,
                new Vector3(0.20f, 0.048f, -0.005f), Vector3.one * 0.018f, warningOff);
            Renderer warningRenderer = warningLamp.GetComponent<Renderer>();

            // First-person cab camera mount point
            GameObject cabCamMount = new GameObject("CabCameraMount");
            cabCamMount.transform.SetParent(interiorRoot.transform, false);
            cabCamMount.transform.localPosition = new Vector3(-0.48f, 0.62f, -0.10f);
            cabCamMount.transform.localRotation = Quaternion.Euler(4f, 0f, 0f);

            // Wire runtime gauge controller
            TruckVehicleController vehicle = prefabRoot.GetComponent<TruckVehicleController>();
            TruckCabGaugeController gaugeController = interiorRoot.AddComponent<TruckCabGaugeController>();
            gaugeController.Configure(vehicle, speedNeedle, rpmNeedle, fuelNeedle, steeringHub, warningRenderer);

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath);
            Debug.Log("DAF 1600 F218 cab interior and live gauge cluster added to " + PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }
    }

    private static void BuildSeat(string name, Transform parent, Vector3 localPos, Material material)
    {
        Transform seat = new GameObject(name).transform;
        seat.SetParent(parent, false);
        seat.localPosition = localPos;

        CreatePrimitivePart("Cushion", PrimitiveType.Cube, seat,
            new Vector3(0f, 0f, 0f), new Vector3(0.48f, 0.12f, 0.48f), material);
        CreatePrimitivePart("Backrest", PrimitiveType.Cube, seat,
            new Vector3(0f, 0.34f, -0.21f), new Vector3(0.48f, 0.58f, 0.10f), material);
    }

    private static Transform BuildGauge(
        string name,
        Transform parent,
        Vector3 localPos,
        float radius,
        Material faceMaterial,
        Material needleMaterial)
    {
        Transform gauge = new GameObject(name).transform;
        gauge.SetParent(parent, false);
        gauge.localPosition = localPos;

        GameObject face = CreatePrimitivePart("DialFace", PrimitiveType.Cylinder, gauge,
            Vector3.zero, new Vector3(radius * 2f, 0.004f, radius * 2f), faceMaterial);
        face.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        Transform needlePivot = new GameObject("NeedlePivot").transform;
        needlePivot.SetParent(gauge, false);
        needlePivot.localPosition = new Vector3(0f, 0f, -0.008f);

        CreatePrimitivePart("Needle", PrimitiveType.Cube, needlePivot,
            new Vector3(0f, radius * 0.35f, 0f), new Vector3(0.005f, radius * 0.72f, 0.004f), needleMaterial);

        return needlePivot;
    }

    private static GameObject CreatePrimitivePart(
        string name,
        PrimitiveType type,
        Transform parent,
        Vector3 localPosition,
        Vector3 localScale,
        Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPosition;
        obj.transform.localScale = localScale;

        Collider collider = obj.GetComponent<Collider>();
        if (collider != null)
            Object.DestroyImmediate(collider);

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.sharedMaterial = material;

        return obj;
    }

    private static Material CreateOrLoadColorMaterial(string name, Color color, float smoothness)
    {
        string folder = "Assets/HeavyHaulers/Vehicles/DAF1600F218/Materials";
        string path = folder + "/" + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null)
            return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit")
                        ?? Shader.Find("Standard")
                        ?? Shader.Find("Diffuse");
        mat = new Material(shader) { name = name };
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", color);
        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Glossiness"))
            mat.SetFloat("_Glossiness", smoothness);

        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }
}
