// This file is part of the Harvest Management library for LANDIS-II.

using Landis.SpatialModeling;
using System.Collections.Generic;

namespace Landis.Library.HarvestManagement
{
    /// <summary>
    /// A cohort cutter that needs to see a stand and all the sites a prescription will cut in
    /// it before any is cut, for example to meet a stand-level residual target.
    /// </summary>
    /// <remarks>
    /// When a prescription's cutter implements this interface, the prescription lists the
    /// selected sites first, calls BeginStand, cuts the sites, then calls EndStand.
    /// </remarks>
    public interface IStandAwareCutter
    {
        void BeginStand(Stand stand, IList<ActiveSite> sitesToCut);

        void EndStand(Stand stand);
    }
}
