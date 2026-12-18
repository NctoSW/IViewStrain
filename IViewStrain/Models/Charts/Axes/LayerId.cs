namespace IViewStrain.Models.Charts.Axes
{
    public enum LayerId
    {
        AccelerometerLayer = 1,
        AngleLayer,
        CurvatureLayer,
        GyroscopeLayer,
        HeightLayer,
        OdopulseLayer,
        PercentLayer,
        RadiusLayer,
        SideYLayer,
        SpeedLayer,
        TemperatureLayer
    }

    public static class LayerIdExt
    {
        public static string GetString(this LayerId layerId) => layerId switch
        {
            LayerId.AccelerometerLayer => nameof(LayerId.AccelerometerLayer),
            LayerId.AngleLayer => nameof(LayerId.AngleLayer),
            LayerId.CurvatureLayer => nameof(LayerId.CurvatureLayer),
            LayerId.GyroscopeLayer => nameof(LayerId.GyroscopeLayer),
            LayerId.HeightLayer => nameof(LayerId.HeightLayer),
            LayerId.OdopulseLayer => nameof(LayerId.OdopulseLayer),
            LayerId.PercentLayer => nameof(LayerId.PercentLayer),
            LayerId.RadiusLayer => nameof(LayerId.RadiusLayer),
            LayerId.SideYLayer => nameof(LayerId.SideYLayer),
            LayerId.SpeedLayer => nameof(LayerId.SpeedLayer),
            LayerId.TemperatureLayer => nameof(LayerId.TemperatureLayer),
            _ => throw new NotImplementedException(layerId.ToString())
        };
    }
}
