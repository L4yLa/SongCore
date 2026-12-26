using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using UnityEngine;
using Zenject;

namespace SongCore.Hooks
{
    /// <summary>
    /// Fixes the song time stuttering more the longer the game runs. <see cref="AudioTimeSyncController"/> derives the
    /// song time from the difference of two floats based on <see cref="Time.timeSinceLevelLoad"/>, which lose precision
    /// as they grow. Counting from the start of the level instead keeps both of them small.
    /// </summary>
    internal sealed class AudioTimeSyncControllerPrecisionHook : IInitializable, IDisposable
    {
        private Hook _timeSinceStartHook = null!;
        private double _startTime;

        public void Initialize()
        {
            _startTime = Time.timeSinceLevelLoadAsDouble;
            _timeSinceStartHook = new Hook(typeof(AudioTimeSyncController).GetProperty(nameof(AudioTimeSyncController.timeSinceStart), BindingFlags.Instance | BindingFlags.NonPublic)!.GetGetMethod(true)!, GetTimeSinceStart, true);
        }

        public void Dispose()
        {
            _timeSinceStartHook.Dispose();
        }

        private float GetTimeSinceStart(Func<AudioTimeSyncController, float> original, AudioTimeSyncController instance)
        {
            return (float)((Time.timeSinceLevelLoadAsDouble - _startTime) * instance._timeScale);
        }
    }
}
