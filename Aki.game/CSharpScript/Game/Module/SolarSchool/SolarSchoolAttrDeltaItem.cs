using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAttrDeltaItem : GridProxyAbstract<SolarSchoolAttrDeltaItemData>
{
	private class EComponents
	{
		public const int TxtConsum = 0;

		public const int TexStateIcon = 1;

		public const int TxtValue = 2;

		public const int SprUp = 3;

		public const int SprDown = 4;

		public const int SprBg = 5;

		public const int TexIcon = 6;

		public const int StateItem = 7;

		public const int SprScratch = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolAttrDeltaItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolAttrDeltaItem solarSchoolAttrDeltaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolAttrDeltaItem.FatigueState = new SolarSchoolFatigueStateItem();
					UniTask val = solarSchoolAttrDeltaItem.FatigueState.CreateThenShowByActorAsync(((UActorComponent)solarSchoolAttrDeltaItem.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private SolarSchoolFatigueStateItem? FatigueState;

	private ESolarSchoolSecondAttr CurrentAttr;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrImportantChanged, OnAttrImportantChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrImportantChanged, OnAttrImportantChanged);
		FatigueState = null;
	}

	public override void Refresh(SolarSchoolAttrDeltaItemData data, bool isSelected, int gridIndex)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		CurrentAttr = data.Attr;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		RefreshScratch();
		Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(instance.ActivityId, (int)data.Attr);
		if (val.HasValue)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(0);
			SolarSchoolAttr value = val.Value;
			instance2.SetLocalTextNew(text, value.Name);
			int delta = data.Delta;
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(GetDeltaText(data.Attr, delta), true);
			}
			RefreshArrow(data.Attr, delta);
			RefreshIcon(val.Value, data);
		}
	}

	private void OnAttrImportantChanged(ESolarSchoolSecondAttr attr)
	{
		if (attr == CurrentAttr)
		{
			RefreshScratch();
		}
	}

	private void RefreshScratch()
	{
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(SolarSchoolGamePlayModel.Instance.PlayerData.IsAttrImportant(CurrentAttr));
		}
	}

	private void RefreshArrow(ESolarSchoolSecondAttr attr, int delta)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = attr == ESolarSchoolSecondAttr.Fatigue;
		UUISprite sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(delta > 0);
		}
		if (sprite != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		UUISprite sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(delta < 0);
		}
		if (sprite2 != null)
		{
			bool flag3 = flag;
			Nullable val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(flag3, ref val);
		}
	}

	private static string GetDeltaText(ESolarSchoolSecondAttr attr, int delta)
	{
		if (attr != ESolarSchoolSecondAttr.Fatigue)
		{
			return Math.Abs(delta).ToString();
		}
		return SolarSchoolUtils.GetAttrDeltaText(attr, delta);
	}

	private void RefreshIcon(SolarSchoolAttr config, SolarSchoolAttrDeltaItemData data)
	{
		bool flag = data.Attr == ESolarSchoolSecondAttr.Fatigue;
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			SetTextureByPath(config.IconSmall, GetTexture(6));
			return;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int paramInt = SolarSchoolConfig.Instance.GetParamInt(instance.ActivityId, "TiredThreshold");
		int paramInt2 = SolarSchoolConfig.Instance.GetParamInt(instance.ActivityId, "SickThreshold");
		int p = (data.HasFatigueBase ? data.FatigueBase : instance.PlayerData.GetAttr(ESolarSchoolSecondAttr.Fatigue));
		FatigueState?.SetStage(SolarSchoolUtils.CalcFatigueStage(p, paramInt, paramInt2));
	}
}
