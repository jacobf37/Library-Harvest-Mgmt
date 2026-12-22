// This file is part of the Harvest Management library for LANDIS-II.

using Landis.SpatialModeling;

namespace Landis.Library.HarvestManagement
{
    /// <summary>
    /// A requirement that depends on what the prescription has already cut, so it is checked
    /// again just before a stand is harvested and not only when stands are ranked.
    /// </summary>
    public interface IHarvestTimeRequirement
        : IRequirement
    {
        /// <summary>
        /// May the stand be harvested now?  Once false, it must stay false for the rest of the
        /// timestep.
        /// </summary>
        bool MetAtHarvest(Stand stand);

        /// <summary>
        /// Called for each site where the prescription cut cohorts.
        /// </summary>
        void SiteHarvested(ActiveSite site);
    }
}
