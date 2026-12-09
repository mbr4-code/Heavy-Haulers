# Touch Driving Controls

## Source component

`TruckTouchDrivingInput` connects touch UI controls to the active `TruckVehicleController`:

- Steering slider: normalized left/right steering from -1 to +1.
- Gear up/down: requests the next forward gear or neutral.
- Reverse and neutral: explicit gear selection requests.
- Transmission mode: switches automatic/manual only while the truck is at or below 1 km/h.
- Gear and transmission labels: display the current runtime state.

The component delegates gear safety to `TruckVehicleController.TrySetGear`; reverse engagement speed, manual clutch requirements and dump-body gear restrictions remain enforced by the vehicle controller.

## Unity Canvas wiring

1. Add `TruckTouchDrivingInput` to the touch-driving HUD object.
2. Assign the active truck controller, or place the HUD under the truck hierarchy for parent lookup.
3. Assign a horizontal steering Slider and set its visual handle/track layout in the Canvas.
4. Assign gear-up, gear-down, reverse, neutral and transmission-mode Buttons.
5. Assign optional legacy UI Text fields for gear and transmission labels.
6. Keep throttle, service-brake and clutch pedals connected through the existing `TruckPedalInput` component. The two components intentionally own separate controls.
7. Ensure an active EventSystem and touch-capable input module exist in the gameplay scene.

## Scope and limits

This component does not create or position UI objects and does not implement a full steering-wheel graphic, camera, transmission simulation or automatic shifting strategy. It is a reusable input binding layer. The scene must supply the final touch layout and test it on the target Android aspect ratios.
