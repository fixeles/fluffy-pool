using JetBrains.Lifetimes;
using UnityEngine;

namespace FPS.Pool
{
	public interface IObjectPool
	{
		T Get<T>(Lifetime lifetime) where T : Component;
		T Get<T>(string key, Lifetime lifetime) where T : Component;
	}
}