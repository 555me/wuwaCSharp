using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Input;

public class InputLayerUnit
{
	public readonly Dictionary<EInputLayer, InputLayer> LayerMap = new Dictionary<EInputLayer, InputLayer>();

	private List<InputLayer> LayerList = new List<InputLayer>();

	public void Add(InputLayer layer)
	{
		EInputLayer layerType = layer.GetLayerType();
		if (LayerMap.TryGetValue(layerType, out InputLayer value))
		{
			value.Clear();
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)68, "[InputLayerUnit]添加的InputLayer类型已存在", new ReadOnlySpan<(string, object)>(("LayerType", (object)layerType)));
		}
		LayerMap[layerType] = layer;
		Sort();
	}

	public void Remove(InputLayer layer)
	{
		EInputLayer layerType = layer.GetLayerType();
		if (LayerMap.ContainsKey(layerType))
		{
			LayerMap.Remove(layerType);
			Sort();
		}
	}

	public void Sort()
	{
		LayerList = new List<InputLayer>(LayerMap.Values);
		LayerList.Sort((InputLayer a, InputLayer b) => b.GetLayerType() - a.GetLayerType());
	}

	public void Clear()
	{
		foreach (InputLayer value in LayerMap.Values)
		{
			value.Clear();
		}
		LayerMap.Clear();
	}

	public List<InputLayer> GetLayerList()
	{
		return LayerList;
	}
}
