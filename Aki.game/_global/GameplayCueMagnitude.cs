using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Camera;

public class GameplayCueMagnitude : GameplayCueBase
{
	private bool IsMagnified;

	private ITagTask? TagCountChangedTask;

	private BaseAttributeComponent? AttributeComponent;

	private BaseTagComponent? TagComponent;

	private BaseBuffComponent? BuffComponent;

	private Nullable MaxAttributeId;

	private float Min;

	private float Max;

	protected float Value;

	private int BuffIdNeedTick;

	private bool CameraPitchTick;

	private float StartFlowTime;

	private bool ExistFlowTimeTick;

	protected override void OnInit()
	{
		Min = CueConfig.Min;
		Max = CueConfig.Max;
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (BuffIdNeedTick != 0)
		{
			float num = ComputeMagnitudeValueByBuff();
			SetMagnitude(num, isLog: false);
			if (num == 0f)
			{
				BuffIdNeedTick = 0;
			}
		}
		else if (CameraPitchTick)
		{
			if (!MathUtils.Instance.IsNearlyEqual((double)Value, (double)CameraController.Instance.MainModel.CameraRotator.Pitch, (double?)null))
			{
				SetMagnitude(CameraController.Instance.MainModel.CameraRotator.Pitch, isLog: false);
			}
		}
		else if (ExistFlowTimeTick)
		{
			SetMagnitude((float)Time.Instance.FlowTime - StartFlowTime, isLog: false);
		}
	}

	protected override void OnCreate()
	{
		InitComponent();
		IsMagnified = StartMagnify();
	}

	protected override void OnDestroy()
	{
		StopMagnify();
	}

	protected virtual void OnSetMagnitude(float normalizedValue)
	{
	}

	public override void OnChangeRole(EntityHandle newEntityHandle)
	{
		StopMagnify();
		base.OnChangeRole(newEntityHandle);
		InitComponent();
		IsMagnified = StartMagnify();
	}

	protected virtual bool UseMagnitude()
	{
		if (CueConfig.Magni != 0)
		{
			return !IsInstant;
		}
		return false;
	}

	public virtual void SyncMagnitude(GameplayCueMagnitude cueRef)
	{
	}

	private bool HasMagnitudeComponent()
	{
		if (AttributeComponent != null && BuffComponent != null && TagComponent != null)
		{
			return true;
		}
		return false;
	}

	private bool StartMagnify()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (!UseMagnitude() || !HasMagnitudeComponent())
		{
			return false;
		}
		float value;
		switch ((ECueMagnitudeType)CueConfig.Magni)
		{
		case ECueMagnitudeType.Attribute:
			if (!Check(CueConfig.AttrId != 0, "属性Id没填！"))
			{
				return false;
			}
			MaxAttributeId = DictionaryExtension.GetValueOrNull<EAttributeType, EAttributeType>((IReadOnlyDictionary<EAttributeType, EAttributeType>)CharacterAttributeTypes.attributeIdsWithMax, (EAttributeType)CueConfig.AttrId);
			if (CueConfig.BListenAttr)
			{
				AttributeComponent.AddListener((EAttributeType)CueConfig.AttrId, OnAttributeChanged, "GameplayCueMagnitude");
				if (MaxAttributeId.HasValue)
				{
					AttributeComponent.AddListener(MaxAttributeId.Value, OnAttributeChanged, "GameplayCueMagnitudeMax");
				}
			}
			value = AttributeComponent.GetCurrentValue((EAttributeType)CueConfig.AttrId);
			if (MaxAttributeId.HasValue)
			{
				Max = AttributeComponent.GetCurrentValue(MaxAttributeId.Value);
			}
			break;
		case ECueMagnitudeType.Tag:
		{
			if (!Check(!string.IsNullOrEmpty(CueConfig.Tag), "Tag没填！"))
			{
				return false;
			}
			int tagIdByName = GameplayTagUtils.GetTagIdByName(CueConfig.Tag);
			if (CueConfig.BListenAttr)
			{
				TagCountChangedTask = TagComponent.ListenForTagAnyCountChanged(tagIdByName, OnTagCountChanged);
			}
			value = TagComponent.GetTagCount(tagIdByName);
			break;
		}
		case ECueMagnitudeType.Level:
			value = ((float?)BuffComponent.GetBuffByHandle(BuffHandleId)?.Level) ?? 1f;
			break;
		case ECueMagnitudeType.RemainDuration:
			if (CueConfig.BListenAttr)
			{
				BuffIdNeedTick = BuffHandleId;
			}
			value = ComputeMagnitudeValueByBuff();
			break;
		case ECueMagnitudeType.CameraPitch:
			CameraPitchTick = CueConfig.BListenAttr;
			value = CameraController.Instance.MainModel.CameraRotator.Pitch;
			break;
		case ECueMagnitudeType.ExistFlowTime:
			StartFlowTime = (float)Time.Instance.FlowTime;
			ExistFlowTimeTick = true;
			value = 0f;
			break;
		default:
			return false;
		}
		return SetMagnitude(value);
	}

	private void StopMagnify()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMagnified)
		{
			return;
		}
		switch ((ECueMagnitudeType)CueConfig.Magni)
		{
		case ECueMagnitudeType.Attribute:
			if (CueConfig.BListenAttr)
			{
				AttributeComponent.RemoveListener((EAttributeType)CueConfig.AttrId, OnAttributeChanged);
				if (MaxAttributeId.HasValue)
				{
					AttributeComponent.RemoveListener(MaxAttributeId.Value, OnAttributeChanged);
				}
			}
			break;
		case ECueMagnitudeType.Tag:
			if (CueConfig.BListenAttr && TagCountChangedTask != null)
			{
				TagCountChangedTask.EndTask();
				TagCountChangedTask = null;
			}
			break;
		case ECueMagnitudeType.RemainDuration:
			if (CueConfig.BListenAttr)
			{
				BuffIdNeedTick = 0;
			}
			break;
		case ECueMagnitudeType.CameraPitch:
			CameraPitchTick = false;
			break;
		case ECueMagnitudeType.ExistFlowTime:
			ExistFlowTimeTick = false;
			break;
		case ECueMagnitudeType.Level:
			break;
		}
	}

	private void OnAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if ((Nullable)attributeId == MaxAttributeId)
		{
			Max = newValue;
		}
		else
		{
			Value = newValue;
		}
		SetMagnitude(Value);
	}

	private void OnTagCountChanged(int tagCount, int tagId, int exactTagId, int oldCount)
	{
		SetMagnitude(tagCount);
	}

	private bool SetMagnitude(float value, bool isLog = true)
	{
		if (!Check(Max >= Min, "Buff特效表Min>Max！有问题"))
		{
			return false;
		}
		Value = value;
		float normalizedValue = Normalize();
		OnSetMagnitude(normalizedValue);
		return true;
	}

	protected virtual float Normalize()
	{
		if (BuffIdNeedTick != 0)
		{
			return Value;
		}
		if (Min == Max)
		{
			return 0f;
		}
		return (MathUtils.Instance.Clamp(Value, Min, Max) - Min) / (Max - Min);
	}

	protected float ToRange(float normalizedValue)
	{
		return normalizedValue * (Max - Min) + Min;
	}

	private bool Check(bool toCheck, string message)
	{
		if (!toCheck)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)29, message, new ReadOnlySpan<(string, object)>(("CueId", (object)CueConfig.Id)));
			return false;
		}
		return true;
	}

	private float ComputeMagnitudeValueByBuff()
	{
		float num = BuffComponent.GetBuffByHandle(BuffHandleId)?.GetRemainDuration() ?? 0f;
		float num2 = BuffComponent.GetBuffByHandle(BuffHandleId)?.Duration ?? 1f;
		if (num2 > 0f)
		{
			return num / num2;
		}
		return 0f;
	}

	private void InitComponent()
	{
		AttributeComponent = ((Entity)EntityHandle.Entity).GetComponent<BaseAttributeComponent>();
		BuffComponent = ((Entity)EntityHandle.Entity).GetComponent<BaseBuffComponent>();
		TagComponent = ((Entity)EntityHandle.Entity).GetComponent<BaseTagComponent>();
	}
}
