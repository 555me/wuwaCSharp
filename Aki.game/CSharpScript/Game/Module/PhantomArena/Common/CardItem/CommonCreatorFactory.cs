using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem;

public class CommonCreatorFactory<TBase>
{
	private Dictionary<Type, Func<object>> FactoryMap = new Dictionary<Type, Func<object>>();

	private Dictionary<Type, Type> TypeMapping = new Dictionary<Type, Type>();

	private Dictionary<string, Type> KeyMapping = new Dictionary<string, Type>();

	public void Register<TChild>() where TChild : TBase, new()
	{
		Type typeFromHandle = typeof(TBase);
		Type typeFromHandle2 = typeof(TChild);
		FactoryMap[typeFromHandle2] = () => new TChild();
		TypeMapping[typeFromHandle2] = typeFromHandle;
	}

	public TChild GetComponent<TChild>() where TChild : TBase, new()
	{
		Type typeFromHandle = typeof(TChild);
		if (TypeMapping.TryGetValue(typeFromHandle, out Type _))
		{
			return (TChild)FactoryMap[typeFromHandle]();
		}
		throw new InvalidOperationException("No factory registered for type " + typeFromHandle.FullName);
	}

	public void RegisterWithKey<TValue>(Enum key) where TValue : TBase, new()
	{
		Type typeFromHandle = typeof(TBase);
		Type typeFromHandle2 = typeof(TValue);
		FactoryMap[typeFromHandle2] = () => new TValue();
		TypeMapping[typeFromHandle2] = typeFromHandle;
		KeyMapping[key.ToString()] = typeFromHandle2;
	}

	public TValue GetComponentWithKey<TValue>(Enum key) where TValue : TBase, new()
	{
		if (KeyMapping.TryGetValue(key.ToString(), out Type value) && FactoryMap.TryGetValue(value, out Func<object> _))
		{
			return (TValue)FactoryMap[value]();
		}
		throw new InvalidOperationException("No factory registered for type " + value.FullName);
	}
}
