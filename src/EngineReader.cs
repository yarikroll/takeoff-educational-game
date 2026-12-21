using System;
using Jundroo.SimplePlanes.ModTools.Interfaces;
using Jundroo.SimplePlanes.ModTools.Interfaces.Parts.Modifiers;
using UnityEngine;

namespace Takeoff
{
    internal static class EngineReader
    {
        public static Powerplant Read(IAircraftScript craft)
        {
            var model = new Powerplant();
            try
            {
                foreach (var part in craft.Parts)
                {
                    foreach (var modifier in part.Modifiers)
                    {
                        if (!(modifier is IEngine engine)) continue;
                        var type = engine.GetType();
                        if (engine.DuctedThrust) { model.Skip(); continue; }
                        double axial = 1;
                        if (part.PartScript is Component c)
                            axial = Mathf.Clamp(Vector3.Dot(c.transform.forward, Quaternion.Euler(craft.Rotation) * Vector3.forward), -1, 1);
                        if (type.Name == "PropEngineAdvanced")
                        {
                            // The designer stores twice the displayed horsepower and diameter in metres.
                            double diameter = Convert.ToDouble(type.GetProperty("Diameter")?.GetValue(engine));
                            model.AddPropeller(engine.Power * .5, diameter, axial);
                        }
                        else if (engine.EngineType == "Turbojet" || engine.EngineType == "AfterburningTurbojet" || engine.EngineType == "Prop")
                        {
                            // Conventional engines store thrust in scaled Unity force units.
                            model.AddRated(100.0 * engine.Power * engine.PowerMultiplier * Math.Max(0, axial));
                        }
                        else model.Skip();
                    }
                }
            }
            catch (Exception ex)
            {
                model.Skip();
                Debug.LogWarning("[takeoff-educational-game] Unsupported engine data. " + ex.Message);
            }
            return model;
        }
    }
}
