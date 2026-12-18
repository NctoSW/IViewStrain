namespace IViewStrain.Models.Charts.Axes
{
    public enum SerieId
    {
        Unknown = 0,
        //######### Table
        Section,
        Feature,
        FeaDescription,
        FeaImage,
        //######### Idat
        IdatSpeed,
        IdatAccelerometerX,
        IdatAccelerometerY,
        IdatAccelerometerZ,
        IdatGyroscopeX,
        IdatGyroscopeY,
        IdatGyroscopeZ,
        IdatTemperatureInt,
        IdatOdopulse1,
        IdatOdopulse2,
        IdatOdopulse3,
        //######### Ndat
        NdatSpeed,
        NdatRoll,
        NdatPitch,
        NdatAzimuth,
        NdatCurvature,
        NdatDirection,
        NdatVCurvature,
        NdatHCurvature,
        NdatVCurvatureForSmallRadius,
        NdatHCurvatureForSmallRadius,
        NdatVCurvatureForMediumRadius,
        NdatHCurvatureForMediumRadius,
        NdatVCurvatureForLargeRadius,
        NdatHCurvatureForLargeRadius,
        NdatLatitude,
        NdatLongitude,
        NdatHeight,
        NdatStrain,
        NdatVStrain,
        NdatHStrain,
        NdatStrainForSmallRadius,
        NdatVStrainForSmallRadius,
        NdatHStrainForSmallRadius,
        NdatStrainForMediumRadius,
        NdatVStrainForMediumRadius,
        NdatHStrainForMediumRadius,
        NdatStrainForLargeRadius,
        NdatVStrainForLargeRadius,
        NdatHStrainForLargeRadius,
        NdatRadius,
        NdatSmallRadius,
        NdatMediumRadius,
        NdatLargeRadius
    }

    public static class SerieIdExt
    {
        public static string GetString(this SerieId serieId)
        {
            return serieId switch
            {
                SerieId.Unknown => nameof(SerieId.Unknown),
                //######### Table
                SerieId.Section => nameof(SerieId.Section),
                SerieId.Feature => nameof(SerieId.Feature),
                SerieId.FeaDescription => nameof(SerieId.FeaDescription),
                SerieId.FeaImage => nameof(SerieId.FeaImage),
                //######### Idat
                SerieId.IdatSpeed => nameof(SerieId.IdatSpeed),
                SerieId.IdatAccelerometerX => nameof(SerieId.IdatAccelerometerX),
                SerieId.IdatAccelerometerY => nameof(SerieId.IdatAccelerometerY),
                SerieId.IdatAccelerometerZ => nameof(SerieId.IdatAccelerometerZ),
                SerieId.IdatGyroscopeX => nameof(SerieId.IdatGyroscopeX),
                SerieId.IdatGyroscopeY => nameof(SerieId.IdatGyroscopeY),
                SerieId.IdatGyroscopeZ => nameof(SerieId.IdatGyroscopeZ),
                SerieId.IdatTemperatureInt => nameof(SerieId.IdatTemperatureInt),
                SerieId.IdatOdopulse1 => nameof(SerieId.IdatOdopulse1),
                SerieId.IdatOdopulse2 => nameof(SerieId.IdatOdopulse2),
                SerieId.IdatOdopulse3 => nameof(SerieId.IdatOdopulse3),
                //######### Ndat
                SerieId.NdatSpeed => nameof(SerieId.NdatSpeed),
                SerieId.NdatRoll => nameof(SerieId.NdatRoll),
                SerieId.NdatPitch => nameof(SerieId.NdatPitch),
                SerieId.NdatAzimuth => nameof(SerieId.NdatAzimuth),
                SerieId.NdatCurvature => nameof(SerieId.NdatCurvature),
                SerieId.NdatDirection => nameof(SerieId.NdatDirection),
                SerieId.NdatVCurvature => nameof(SerieId.NdatVCurvature),
                SerieId.NdatHCurvature => nameof(SerieId.NdatHCurvature),
                SerieId.NdatVCurvatureForSmallRadius => nameof(SerieId.NdatVCurvatureForSmallRadius),
                SerieId.NdatHCurvatureForSmallRadius => nameof(SerieId.NdatHCurvatureForSmallRadius),
                SerieId.NdatVCurvatureForMediumRadius => nameof(SerieId.NdatVCurvatureForMediumRadius),
                SerieId.NdatHCurvatureForMediumRadius => nameof(SerieId.NdatHCurvatureForMediumRadius),
                SerieId.NdatVCurvatureForLargeRadius => nameof(SerieId.NdatVCurvatureForLargeRadius),
                SerieId.NdatHCurvatureForLargeRadius => nameof(SerieId.NdatHCurvatureForLargeRadius),
                SerieId.NdatLatitude => nameof(SerieId.NdatLatitude),
                SerieId.NdatLongitude => nameof(SerieId.NdatLongitude),
                SerieId.NdatHeight => nameof(SerieId.NdatHeight),
                SerieId.NdatStrain => nameof(SerieId.NdatStrain),
                SerieId.NdatVStrain => nameof(SerieId.NdatVStrain),
                SerieId.NdatHStrain => nameof(SerieId.NdatHStrain),
                SerieId.NdatStrainForSmallRadius => nameof(SerieId.NdatStrainForSmallRadius),
                SerieId.NdatVStrainForSmallRadius => nameof(SerieId.NdatVStrainForSmallRadius),
                SerieId.NdatHStrainForSmallRadius => nameof(SerieId.NdatHStrainForSmallRadius),
                SerieId.NdatStrainForMediumRadius => nameof(SerieId.NdatStrainForMediumRadius),
                SerieId.NdatVStrainForMediumRadius => nameof(SerieId.NdatVStrainForMediumRadius),
                SerieId.NdatHStrainForMediumRadius => nameof(SerieId.NdatHStrainForMediumRadius),
                SerieId.NdatStrainForLargeRadius => nameof(SerieId.NdatStrainForLargeRadius),
                SerieId.NdatVStrainForLargeRadius => nameof(SerieId.NdatVStrainForLargeRadius),
                SerieId.NdatHStrainForLargeRadius => nameof(SerieId.NdatHStrainForLargeRadius),
                SerieId.NdatRadius => nameof(SerieId.NdatRadius),
                SerieId.NdatSmallRadius => nameof(SerieId.NdatSmallRadius),
                SerieId.NdatMediumRadius => nameof(SerieId.NdatMediumRadius),
                SerieId.NdatLargeRadius => nameof(SerieId.NdatLargeRadius),
                _ => throw new NotImplementedException(serieId.ToString())
            };
        }
    }
}
