using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class UiMotorDecorationComponent : UiModelComponentBase
{
	private readonly Dictionary<int, List<SkeletalObserverHandle>> MotorDecorationMap = new Dictionary<int, List<SkeletalObserverHandle>>();

	private UiModelDataComponent? ModelDataComponent;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		InitDecorationSkeletalObserver();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeMotorModelLoad);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMotorModelReady);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeMotorModelLoad);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnMotorModelReady);
		RemoveAllDecorationSkeletalObserver();
	}

	public bool IsMotorModelLoaded()
	{
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null)
		{
			return false;
		}
		return modelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete;
	}

	public SkeletalObserverHandle? GetDecorationHandle(int decorationPart, int index)
	{
		if (MotorDecorationMap.TryGetValue(decorationPart, out List<SkeletalObserverHandle> value) && index >= 0 && index < value.Count)
		{
			return value[index];
		}
		return null;
	}

	public void InitDecorationSkeletalObserver()
	{
		int[] mOTORCYCLE_DIY_DECORATION_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
		foreach (int key in mOTORCYCLE_DIY_DECORATION_PART)
		{
			SkeletalObserverHandle item = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.MotorDecorationOnMotor);
			MotorDecorationMap[key] = new List<SkeletalObserverHandle> { item };
		}
	}

	public void RemoveAllDecorationSkeletalObserver()
	{
		foreach (List<SkeletalObserverHandle> value in MotorDecorationMap.Values)
		{
			foreach (SkeletalObserverHandle item in value)
			{
				SkeletalObserverManager.DestroySkeletalObserver(item);
			}
		}
		MotorDecorationMap.Clear();
	}

	public void RemoveDecorationSkeletalObserver(int decorationPart, int? index = null)
	{
		if (!MotorDecorationMap.TryGetValue(decorationPart, out List<SkeletalObserverHandle> value))
		{
			return;
		}
		if (index.HasValue)
		{
			int value2 = index.Value;
			if (value2 >= 0 && value2 < value.Count)
			{
				SkeletalObserverManager.DestroySkeletalObserver(value[value2]);
				value.RemoveAt(value2);
			}
			return;
		}
		foreach (SkeletalObserverHandle item in value)
		{
			SkeletalObserverManager.DestroySkeletalObserver(item);
		}
		MotorDecorationMap.Remove(decorationPart);
	}

	public void ShowAllDecoration(bool isShow)
	{
		if (isShow && !IsMotorModelLoaded())
		{
			return;
		}
		foreach (List<SkeletalObserverHandle> value in MotorDecorationMap.Values)
		{
			foreach (SkeletalObserverHandle item in value)
			{
				if (item?.Model != null)
				{
					UiModelUtil.Instance.SetVisible(item.Model, isShow);
				}
			}
		}
	}

	public void AddDecorationMesh(int decorationPart, int decorationId)
	{
		SkeletalObserverHandle item = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.MotorDecorationOnMotor);
		if (!MotorDecorationMap.TryGetValue(decorationPart, out List<SkeletalObserverHandle> value))
		{
			value = new List<SkeletalObserverHandle>();
			MotorDecorationMap[decorationPart] = value;
		}
		value.Add(item);
	}

	private void OnBeforeMotorModelLoad()
	{
		ShowAllDecoration(isShow: false);
	}

	private void OnMotorModelReady()
	{
		ShowAllDecoration(isShow: true);
	}
}
