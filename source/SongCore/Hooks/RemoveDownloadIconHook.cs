using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using SongCore.OverrideClasses;
using Zenject;

namespace SongCore.Hooks
{
    /// <summary>
    /// This removes the download icon from empty SongCore level packs, which the game shows on any pack with no owned levels.
    /// Playlists also use the custom level pack prefix, so packs are matched by type to keep the icon other mods set on them.
    /// </summary>
    internal class RemoveDownloadIconHook : IInitializable, IDisposable
    {
        private Hook _setDownloadIconVisibleHook = null!;

        public void Initialize()
        {
            _setDownloadIconVisibleHook = new Hook(typeof(AnnotatedBeatmapLevelCollectionCell).GetMethod(nameof(AnnotatedBeatmapLevelCollectionCell.SetDownloadIconVisible), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!, HideDownloadIcon, true);
        }

        public void Dispose()
        {
            _setDownloadIconVisibleHook.Dispose();
        }

        private static void HideDownloadIcon(Action<AnnotatedBeatmapLevelCollectionCell, bool> original, AnnotatedBeatmapLevelCollectionCell instance, bool visible)
        {
            original(instance, visible && instance._beatmapLevelPack is not SongCoreCustomBeatmapLevelPack);
        }
    }
}
