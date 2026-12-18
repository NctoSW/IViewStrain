using System.Text;
using IViewStrain.Models.Charts;
using IViewStrain.Models.Charts.Axes;
using Ncto.Luk.Charts.WPF;
using Ncto.Luk.iViewData.DataChannels;

namespace IViewStrain.Repository.VisualConfig
{
    public abstract class SeriesFactory
    {
        protected static SerieInfo _serieInfo;
        protected static FigureSerieBitmappedWPF _serieLine;
        protected static ChannelLinesSerieBitmappedWPF _serieLines;

        // Data

        // Idat
        public static void InitIdatSeries(ChartConstructor chartCtor, Dictionary<ChannelId, DataChannel[]> idatChannels)
        {
            if (chartCtor.ChartLayers?.Count < 1) return;
            if (idatChannels is null) return;

            foreach (var layer in chartCtor.ChartLayers)
            {
                if (string.Equals(layer.Uid, LayerId.AccelerometerLayer.GetString())) SetSeriesIdatAccelerometer(layer, chartCtor.AccelerometerAxis, idatChannels);
                if (string.Equals(layer.Uid, LayerId.GyroscopeLayer.GetString())) SetSeriesIdatGyroscope(layer, chartCtor.GyroscopeAxis, idatChannels);
                if (string.Equals(layer.Uid, LayerId.OdopulseLayer.GetString())) SetSeriesIdatOdopulse(layer, chartCtor.OdopulseAxis, idatChannels);
                if (string.Equals(layer.Uid, LayerId.SpeedLayer.GetString())) SetSeriesIdatSpeed(layer, chartCtor.SpeedAxis, idatChannels);
                if (string.Equals(layer.Uid, LayerId.TemperatureLayer.GetString())) SetSeriesIdatTemperature(layer, chartCtor.TemperatureAxis, idatChannels);
            }
        }

        // Ndat
        public static void InitNdatSeries(ChartConstructor chartCtor, Dictionary<ChannelId, DataChannel[]> ndatChannels)
        {
            if (chartCtor.ChartLayers?.Count < 1) return;
            if (ndatChannels is null) return;

            foreach (var layer in chartCtor.ChartLayers)
            {
                if (string.Equals(layer.Uid, LayerId.AngleLayer.GetString())) SetSeriesNdatAngle(layer, chartCtor.AngleAxis, ndatChannels);
                if (string.Equals(layer.Uid, LayerId.CurvatureLayer.GetString())) SetSeriesNdatCurvature(layer, chartCtor.CurvatureAxis, ndatChannels);
                if (string.Equals(layer.Uid, LayerId.HeightLayer.GetString())) SetSeriesNdatHeight(layer, chartCtor.HeightAxis, ndatChannels);
                if (string.Equals(layer.Uid, LayerId.PercentLayer.GetString())) SetSeriesNdatPercent(layer, chartCtor.PercentAxis, ndatChannels);
                if (string.Equals(layer.Uid, LayerId.SpeedLayer.GetString())) SetSeriesNdatSpeed(layer, chartCtor.SpeedAxis, ndatChannels);
                if (string.Equals(layer.Uid, LayerId.RadiusLayer.GetString())) SetSeriesNdatRadius(layer, chartCtor.RadiusAxis, ndatChannels);
            }
        }

        // Table


        #region IdatProvider

        private static void SetSeriesIdatAccelerometer(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            if (!channels.TryGetValue(ChannelId.IdatA, out DataChannel[] a)) return;

            var app = App.Current;
            //############# Акселерометр X
            string serieName = SerieId.IdatAccelerometerX.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = a[0],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatAccelerometerX, app.TryFindResource("VSstr_AccelerometerX") as string, _serieLine);
            axis.AddSerie(_serieInfo);

            //############# Акселерометр Y
            serieName = SerieId.IdatAccelerometerY.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = a[1],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatAccelerometerY, app.TryFindResource("VSstr_AccelerometerY") as string, _serieLine);
            axis.AddSerie(_serieInfo);

            //############# Акселерометр Z
            serieName = SerieId.IdatAccelerometerZ.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = a[2],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatAccelerometerZ, app.TryFindResource("VSstr_AccelerometerZ") as string, _serieLine);
            axis.AddSerie(_serieInfo);
        }
        private static void SetSeriesIdatGyroscope(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            if (!channels.TryGetValue(ChannelId.IdatG, out DataChannel[] g)) return;

            var app = App.Current;
            //############# Гироскоп X
            string serieName = SerieId.IdatGyroscopeX.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = g[0],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatGyroscopeX, app.TryFindResource("VSstr_GyroscopeX") as string, _serieLine);
            axis.AddSerie(_serieInfo);

            //############# Гироскоп Y
            serieName = SerieId.IdatGyroscopeY.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = g[1],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatGyroscopeY, app.TryFindResource("VSstr_GyroscopeY") as string, _serieLine);
            axis.AddSerie(_serieInfo);

            //############# Гироскоп Z
            serieName = SerieId.IdatGyroscopeZ.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = g[2],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatGyroscopeZ, app.TryFindResource("VSstr_GyroscopeZ") as string, _serieLine);
            axis.AddSerie(_serieInfo);
        }
        private static void SetSeriesIdatOdopulse(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            if (!channels.TryGetValue(ChannelId.IdatOdopulse, out DataChannel[] o)) return;

            string title = App.Current.TryFindResource("VSstr_Odoimpulses") as string;
            //############# Счетчик 1 одометра
            string serieName = SerieId.IdatOdopulse1.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = o[0],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatOdopulse1, title, _serieLine);
            axis.AddSerie(_serieInfo);

            //############# Счетчик 2 одометра
            serieName = SerieId.IdatOdopulse2.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = o[1],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatOdopulse2, title, _serieLine);
            axis.AddSerie(_serieInfo);

            //############# Счетчик 3 одометра
            serieName = SerieId.IdatOdopulse3.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = o[2],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatOdopulse3, title, _serieLine);
            axis.AddSerie(_serieInfo);
        }
        private static void SetSeriesIdatSpeed(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            if (!channels.TryGetValue(ChannelId.IdatSpeed, out DataChannel[] s)) return;

            string serieName = SerieId.IdatSpeed.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = s[0],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                Uid = serieName,
                Name = serieName
            };
            
            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatSpeed, App.Current.TryFindResource("VSstr_Speed") as string, _serieLine);
            axis.AddSerie(_serieInfo);
        }
        private static void SetSeriesIdatTemperature(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            if (!channels.TryGetValue(ChannelId.IdatTemperature, out DataChannel[] t)) return;

            string titel = App.Current.TryFindResource("VSstr_InternalTemperatures") as string;
            string serieName = SerieId.IdatTemperatureInt.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.IdatDistance][0],
                YData = t[0],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                HittestEnabled = true,
                Uid = serieName,
                Name = serieName
            };
            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.IdatTemperatureInt, titel, _serieLine);
            axis.AddSerie(_serieInfo);
        }

        #endregion

        #region NdatProvider

        private static void SetSeriesNdatAngle(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;

            var app = App.Current;
            //############# Крен
            if (channels.TryGetValue(ChannelId.NdatRoll, out DataChannel[] roll))
            {
                string serieName = SerieId.NdatRoll.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = roll[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatRoll, app.TryFindResource("VSstr_Roll") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Тангаж
            if (channels.TryGetValue(ChannelId.NdatPitch, out DataChannel[] pitch))
            {
                string serieName = SerieId.NdatPitch.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = pitch[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatPitch, app.TryFindResource("VSstr_Pitch") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Азимут
            if (channels.TryGetValue(ChannelId.NdatAzimuth, out DataChannel[] azimuth))
            {
                string serieName = SerieId.NdatAzimuth.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = azimuth[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatAzimuth, app.TryFindResource("VSstr_Azimuth") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Направление изгиба
            if (channels.TryGetValue(ChannelId.NdatDirection, out DataChannel[] direction))
            {
                string serieName = SerieId.NdatDirection.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = direction[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatDirection, app.TryFindResource("VSstr_BendDirection") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Широта (WGS 84)
            if (channels.TryGetValue(ChannelId.NdatLatitude, out DataChannel[] latitud))
            {
                string serieName = SerieId.NdatLatitude.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = latitud[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatLatitude, app.TryFindResource("VSstr_LatitudeWGS") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Долгота (WGS 84)
            if (channels.TryGetValue(ChannelId.NdatLongitude, out DataChannel[] longitud))
            {
                string serieName = SerieId.NdatLongitude.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = longitud[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatLongitude, app.TryFindResource("VSstr_LongitudeWGS") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }
        }
        private static void SetSeriesNdatCurvature(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;

            var app = App.Current;
            //############# Модуль общей кривизны
            if (channels.TryGetValue(ChannelId.NdatCurvature, out DataChannel[] curvat))
            {
                string serieName = SerieId.NdatCurvature.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = curvat[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatCurvature, app.TryFindResource("VSstr_ModulusTotalCurvature") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Синтетическая кривизна в вертикальной плоскости
            if (channels.TryGetValue(ChannelId.NdatVCurvature, out DataChannel[] vCurvat))
            {
                string serieName = SerieId.NdatVCurvature.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vCurvat[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVCurvature, app.TryFindResource("VSstr_SyntheticCurvatureVerticalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Синтетическая кривизна в горизонтальной плоскости
            if (channels.TryGetValue(ChannelId.NdatHCurvature, out DataChannel[] hCurvat))
            {
                string serieName = SerieId.NdatHCurvature.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hCurvat[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHCurvature, app.TryFindResource("VSstr_SyntheticCurvatureHorizontalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Кривизна в вертикальной плоскости для малых радиусов
            if (channels.TryGetValue(ChannelId.NdatVCurvatureForSmallRadius, out DataChannel[] vCurvatSm))
            {
                string serieName = SerieId.NdatVCurvatureForSmallRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vCurvatSm[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVCurvatureForSmallRadius, app.TryFindResource("VSstr_CurvatureSmallRadiusVerticalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Кривизна в горизонтальной плоскости для малых радиусов
            if (channels.TryGetValue(ChannelId.NdatHCurvatureForSmallRadius, out DataChannel[] hCurvatSm))
            {
                string serieName = SerieId.NdatHCurvatureForSmallRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hCurvatSm[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHCurvatureForSmallRadius, app.TryFindResource("VSstr_CurvatureSmallRadiusHorizontalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Кривизна в вертикальной плоскости для средних радиусов
            if (channels.TryGetValue(ChannelId.NdatVCurvatureForMediumRadius, out DataChannel[] vCurvatMid))
            {
                string serieName = SerieId.NdatVCurvatureForMediumRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vCurvatMid[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVCurvatureForMediumRadius, app.TryFindResource("VSstr_CurvatureMediumRadiusVerticalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Кривизна в горизонтальной плоскости для средних радиусов
            if (channels.TryGetValue(ChannelId.NdatHCurvatureForMediumRadius, out DataChannel[] hCurvatMid))
            {
                string serieName = SerieId.NdatHCurvatureForMediumRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hCurvatMid[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHCurvatureForMediumRadius, app.TryFindResource("VSstr_CurvatureMediumRadiusHorizontalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Кривизна в вертикальной плоскости для больших радиусов
            if (channels.TryGetValue(ChannelId.NdatVCurvatureForLargeRadius, out DataChannel[] vCurvatLar))
            {
                string serieName = SerieId.NdatVCurvatureForLargeRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vCurvatLar[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVCurvatureForLargeRadius, app.TryFindResource("VSstr_CurvatureLargeRadiusVerticalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Кривизна в горизонтальной плоскости для больших радиусов
            if (channels.TryGetValue(ChannelId.NdatHCurvatureForLargeRadius, out DataChannel[] hCurvatLar))
            {
                string serieName = SerieId.NdatHCurvatureForLargeRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hCurvatLar[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHCurvatureForLargeRadius, app.TryFindResource("VSstr_CurvatureLargeRadiusHorizontalPlane") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }
        }
        private static void SetSeriesNdatHeight(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            if (!channels.TryGetValue(ChannelId.NdatHeight, out DataChannel[] height)) return;

            string serieName = SerieId.NdatHeight.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.NdatDistance][0],
                YData = height[0],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.NdatHeight, App.Current.TryFindResource("VSstr_HeightWGS") as string, _serieLine);
            axis.AddSerie(_serieInfo);
        }
        private static void SetSeriesNdatPercent(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            var app = App.Current;

            //############# Полная осевая деформация
            if (channels.TryGetValue(ChannelId.NdatStrain, out DataChannel[] strain))
            {
                string serieName = SerieId.NdatStrain.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = strain[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatStrain, app.TryFindResource("VSstr_TotalAxialStrain") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Вертикальная осевая деформация
            if (channels.TryGetValue(ChannelId.NdatVStrain, out DataChannel[] vStrain))
            {
                string serieName = SerieId.NdatVStrain.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vStrain[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVStrain, app.TryFindResource("VSstr_VerticalAxialStarin") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Горизонтальная осевая деформация
            if (channels.TryGetValue(ChannelId.NdatHStrain, out DataChannel[] hStrain))
            {
                string serieName = SerieId.NdatHStrain.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hStrain[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHStrain, app.TryFindResource("VSstr_HorizontalAxialStrain") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Полная осевая деформация для малых радиусов
            if (channels.TryGetValue(ChannelId.NdatStrainForSmallRadius, out DataChannel[] strainSR))
            {
                string serieName = SerieId.NdatStrainForSmallRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = strainSR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatStrainForSmallRadius, app.TryFindResource("VSstr_TotalAxialStrainSmallRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Вертикальная осевая деформация для малых радиусов
            if (channels.TryGetValue(ChannelId.NdatVStrainForSmallRadius, out DataChannel[] vStrainSR))
            {
                string serieName = SerieId.NdatVStrainForSmallRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vStrainSR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVStrainForSmallRadius, app.TryFindResource("VSstr_VerticalAxialStarinSmallRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Горизонтальная осевая деформация для малых радиусов
            if (channels.TryGetValue(ChannelId.NdatHStrainForSmallRadius, out DataChannel[] hStrainSR))
            {
                string serieName = SerieId.NdatHStrainForSmallRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hStrainSR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHStrainForSmallRadius, app.TryFindResource("VSstr_HorizontalAxialStarinSmallRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Полная осевая деформация для средних радиусов
            if (channels.TryGetValue(ChannelId.NdatStrainForMediumRadius, out DataChannel[] strainMR))
            {
                string serieName = SerieId.NdatStrainForMediumRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = strainMR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatStrainForMediumRadius, app.TryFindResource("VSstr_TotalAxialStrainMediumRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Вертикальная осевая деформация для средних радиусов
            if (channels.TryGetValue(ChannelId.NdatVStrainForMediumRadius, out DataChannel[] vStrainMR))
            {
                string serieName = SerieId.NdatVStrainForMediumRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vStrainMR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVStrainForMediumRadius, app.TryFindResource("VSstr_VerticalAxialStarinMediumRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Горизонтальная осевая деформация для средних радиусов
            if (channels.TryGetValue(ChannelId.NdatHStrainForMediumRadius, out DataChannel[] hStrainMR))
            {
                string serieName = SerieId.NdatHStrainForMediumRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hStrainMR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHStrainForMediumRadius, app.TryFindResource("VSstr_HorizontalAxialStarinMediumRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Полная осевая деформация для больших радиусов
            if (channels.TryGetValue(ChannelId.NdatStrainForLargeRadius, out DataChannel[] strainLR))
            {
                string serieName = SerieId.NdatStrainForLargeRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = strainLR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatStrainForLargeRadius, app.TryFindResource("VSstr_TotalAxialStrainLargeRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Вертикальная осевая деформация для больших радиусов
            if (channels.TryGetValue(ChannelId.NdatVStrainForLargeRadius, out DataChannel[] vStrainLR))
            {
                string serieName = SerieId.NdatVStrainForLargeRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = vStrainLR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatVStrainForLargeRadius, app.TryFindResource("VSstr_VerticalAxialStarinLargeRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Горизонтальная осевая деформация для больших радиусов
            if (channels.TryGetValue(ChannelId.NdatHStrainForLargeRadius, out DataChannel[] hStrainLR))
            {
                string serieName = SerieId.NdatHStrainForLargeRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = hStrainLR[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatHStrainForLargeRadius, app.TryFindResource("VSstr_HorizontalAxialStarinLargeRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }
        }
        private static void SetSeriesNdatSpeed(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;
            if (!channels.TryGetValue(ChannelId.NdatSpeed, out DataChannel[] s)) return;

            string serieName = SerieId.NdatSpeed.GetString();
            _serieLine = new()
            {
                XData = channels[ChannelId.NdatDistance][0],
                YData = s[0],
                Visible = false,
                AreFiguresVisible = true,
                ApproximationMode = ApproximationModes.Linear,
                FitToYBaseValue = false,
                IsLineVisible = true,
                Uid = serieName,
                Name = serieName
            };

            layer.AddSerie(_serieLine);
            _serieInfo = new(SerieId.NdatSpeed, App.Current.TryFindResource("VSstr_Speed") as string, _serieLine);
            axis.AddSerie(_serieInfo);
        }
        private static void SetSeriesNdatRadius(ChartLayer layer, AxisInfo axis, Dictionary<ChannelId, DataChannel[]> channels)
        {
            if (layer is null || axis is null) return;

            var app = App.Current;
            //############# Радиус кривизны
            if (channels.TryGetValue(ChannelId.NdatRadius, out DataChannel[] rad))
            {
                string serieName = SerieId.NdatRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = rad[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatRadius, app.TryFindResource("VSstr_CurvatureRadius") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Малый радиус кривизны
            if (channels.TryGetValue(ChannelId.NdatSmallRadius, out DataChannel[] sRad))
            {
                string serieName = SerieId.NdatSmallRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = sRad[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatSmallRadius, app.TryFindResource("VSstr_SmallRadiusCurvature") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Cредний радиус кривизны
            if (channels.TryGetValue(ChannelId.NdatMediumRadius, out DataChannel[] mRad))
            {
                string serieName = SerieId.NdatMediumRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = mRad[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatMediumRadius, app.TryFindResource("VSstr_MediumRadiusCurvature") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }

            //############# Большой радиус кривизны
            if (channels.TryGetValue(ChannelId.NdatLargeRadius, out DataChannel[] lRad))
            {
                string serieName = SerieId.NdatLargeRadius.GetString();
                _serieLine = new()
                {
                    XData = channels[ChannelId.NdatDistance][0],
                    YData = lRad[0],
                    Visible = false,
                    AreFiguresVisible = true,
                    ApproximationMode = ApproximationModes.Linear,
                    FitToYBaseValue = false,
                    IsLineVisible = true,
                    Uid = serieName,
                    Name = serieName
                };

                layer.AddSerie(_serieLine);
                _serieInfo = new(SerieId.NdatLargeRadius, app.TryFindResource("VSstr_LargeRadiusCurvature") as string, _serieLine);
                axis.AddSerie(_serieInfo);
            }
        }

        #endregion
    }
}
