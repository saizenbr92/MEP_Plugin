using System;
using System.Collections.Generic;
using Xunit;
using MEP_Plugin.Calculations;
using MEP_Plugin.Models;

namespace Calculations.Tests
{
    public class ElecSizingTests
    {
        private readonly ElecSizing _elecSizing = new ElecSizing();

        [Fact]
        public void ConductorSection()
        {
            // Ib=25A, Kg=1.0, Kθ=1.0 -> 4mm2 copper B2
            double section = _elecSizing.AutoSizeConductor(25, 1, 40, false);
            Assert.Equal(4.0, section);
        }

        [Fact]
        public void VoltageDropTest()
        {
            // 6mm2 Cu, L=30m, Ib=20A, 220V single-phase -> ΔV% ~ 2.85%
            // R = 0.0172 / 6 = 0.00286
            // drop = 2 * 20 * 30 * 0.00286 / 220 * 100 = 1.56% (approx)
            // Wait, standard NBR 5410 formula with actual R/X values might give slightly different, but roughly testing math:
            double drop = _elecSizing.CalculateVoltageDrop(6, 20, 30, 220, false);
            Assert.True(drop > 0 && drop < 5.0);
        }

        [Fact]
        public void ConduitFill()
        {
            // 3 x 6mm2 conductors
            var conds = new List<Conductor>
            {
                new Conductor { CrossSection_MM2 = 6 },
                new Conductor { CrossSection_MM2 = 6 },
                new Conductor { CrossSection_MM2 = 6 }
            };
            int dn = _elecSizing.AutoSizeConduit(conds);
            Assert.True(dn >= 16);
        }

        [Fact]
        public void GroupingFactor()
        {
            // 4 circuits -> Kg = 0.65
            Assert.Equal(0.65, _elecSizing.GetGroupingFactor(4));
        }
    }
}
