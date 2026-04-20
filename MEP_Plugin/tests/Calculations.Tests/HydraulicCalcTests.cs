using System;
using Xunit;
using MEP_Plugin.Calculations;

namespace Calculations.Tests
{
    public class HydraulicCalcTests
    {
        private readonly HeadLossCalc _headLossCalc = new HeadLossCalc();
        private readonly HydroSizing _hydroSizing = new HydroSizing();

        [Fact]
        public void HW_GradientTest()
        {
            double q_m3s = 0.5 / 1000.0;
            double d_m = 0.025;
            double j = _headLossCalc.CalculateHazenWilliamsGradient(q_m3s, d_m, 150);
            Assert.True(j > 0.01 && j < 0.1); 
            // Just verifying it computes a reasonable positive number.
        }

        [Fact]
        public void DW_LossTest()
        {
            // Q=1.0 L/s, DN32 (ID=0.0288m), L=10m
            double d_m = 0.0288;
            double v = (1.0/1000.0) / (Math.PI * Math.Pow(d_m/2, 2));
            double f = 0.018; // assumed
            double hf = _headLossCalc.CalculateDarcyWeisbachLoss(f, 10, d_m, v);
            
            Assert.True(hf > 0);
        }

        [Fact]
        public void ChurchillFrictionTest_Laminar()
        {
            // Re=1500 -> f = 64/1500
            double f = _headLossCalc.CalculateChurchillFriction(1500, 0.000001, 0.025);
            Assert.Equal(64.0 / 1500.0, f, 3);
        }

        [Fact]
        public void ChurchillFrictionTest_Turbulent()
        {
            // Re=100000, e/D=1e-5
            double f = _headLossCalc.CalculateChurchillFriction(100000, 1e-5 * 0.025, 0.025);
            Assert.InRange(f, 0.017, 0.019);
        }

        [Fact]
        public void AutoSize_SupplyPipe()
        {
            // 10 UH -> 0.5 L/s. Auto size limit V <= 3, J <= 0.020
            double flow = _hydroSizing.HunterToFlow(10);
            int dn = _hydroSizing.AutoSizeWaterSupply(flow, "PVC");
            Assert.True(dn >= 25); 
        }

        [Fact]
        public void HunterUH_ToFlow()
        {
            // 20 UH -> 0.70 L/s
            Assert.Equal(0.70, _hydroSizing.HunterToFlow(20), 2);
        }

        [Fact]
        public void SewerMinDN()
        {
            // 5 UD -> DN75
            Assert.Equal(75, _hydroSizing.GetSewageMinDN(5));
        }

        [Fact]
        public void RainFlow()
        {
            // 100 m2, 150 mm/h -> 0.25 L/s
            var calc = new RainfallCalc();
            Assert.Equal(0.25, calc.CalculateDesignFlow(100, 150));
        }
    }
}
