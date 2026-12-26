using System;
using System.Linq;
using MonoMod.RuntimeDetour;

namespace SongCore.Hooks
{
    // TODO: Remove missing characteristic. Might end up in wiped save data.
    /// <summary>
    /// Adds the custom characteristics to the game's lookup.
    /// Not bound with Zenject: the player data is parsed while the app container is being installed, and the stats of
    /// every characteristic that is unknown at that point are discarded.
    /// The instance must be kept alive for the whole session, since a collected <see cref="Hook"/> undoes itself.
    /// </summary>
    internal sealed class CustomCharacteristicsHook
    {
        private readonly Hook _getBeatmapCharacteristicBySerializedNameHook;

        public CustomCharacteristicsHook()
        {
            _getBeatmapCharacteristicBySerializedNameHook = new Hook(typeof(BeatmapCharacteristicCollection).GetMethod(nameof(BeatmapCharacteristicCollection.GetBeatmapCharacteristicBySerializedName))!, GetCustomCharacteristic, true);
        }

        private BeatmapCharacteristicSO? GetCustomCharacteristic(Func<BeatmapCharacteristicCollection, string, BeatmapCharacteristicSO> original, BeatmapCharacteristicCollection instance, string serializedName)
        {
            var result = original(instance, serializedName);

            if (result != null)
            {
                return result;
            }

            var customCharacteristic = Collections.customCharacteristics.FirstOrDefault(c => c.serializedName == serializedName);
            return customCharacteristic != null ? customCharacteristic : Collections.customCharacteristics.FirstOrDefault(c => c.serializedName == "MissingCharacteristic");
        }
    }
}
