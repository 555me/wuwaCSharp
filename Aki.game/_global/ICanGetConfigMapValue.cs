using System;

public interface ICanGetConfigMapValue
{
	string GetConfigMapValue(int key);

	bool GetPairConfigKey<T>(T key, out T pairKey) where T : Enum;

	bool GetPairConfigKey(int key, out int pairKey);

	float GetConfigValue(string key);
}
