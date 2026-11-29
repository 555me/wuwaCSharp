using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Phantom.Vision.View;

public class VisionDetailDescContentItem : GridProxyAbstract<VisionDetailDesc>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailDescContentItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionDetailDescContentItem visionDetailDescContentItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionDetailDescContentItem.VisionFetterSuitItem = new VisionFetterSuitItem(visionDetailDescContentItem.GetItem(5));
					UniTask val = visionDetailDescContentItem.VisionFetterSuitItem.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				visionDetailDescContentItem.VisionFetterSuitItem.SetActive(visibility: true);
				visionDetailDescContentItem.SetUiActive(visibility: true);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly bool AnimationState = true;

	protected VisionDetailDesc? CurrentData;

	private VisionFetterSuitItem? VisionFetterSuitItem;

	private VisionDetailDesc? Data;

	public override void Refresh(VisionDetailDesc data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetItem(7));
	}

	public void Update(VisionDetailDesc data)
	{
		Data = data;
		if (Data != null)
		{
			RefreshActiveContentItem(data);
			RefreshActiveStateItem(data);
			RefreshContent(data);
			RefreshElement(data);
			RefreshNoneItem(data);
			RefreshAnimation(data);
			RefreshSimplyAnimation(data);
		}
	}

	private void RefreshSimplyAnimation(VisionDetailDesc data)
	{
		if (data.NeedSimplyStateChangeAnimation && data.AnimationState)
		{
			LevelSequencePlayer.StopSequenceByKey("Switch", needEvent: false, toLastFrame: true);
			LevelSequencePlayer.PlayLevelSequenceByName("Switch");
		}
	}

	private void RefreshAnimation(VisionDetailDesc data)
	{
		if (AnimationState && data.AnimationState)
		{
			string text = null;
			bool flag = false;
			if (data.GreenActiveState && data.NewState && data.FetterId > 0)
			{
				text = "Choose";
				flag = true;
			}
			if (data.FetterId > 0 && !flag && data.FetterData.ActiveState)
			{
				text = "Activate";
			}
			string currentSequence = LevelSequencePlayer.GetCurrentSequence();
			if (currentSequence != null && text != currentSequence)
			{
				LevelSequencePlayer.StopSequenceByKey(currentSequence, needEvent: false, toLastFrame: true);
			}
			if (text != null)
			{
				if (text != currentSequence)
				{
					LevelSequencePlayer.PlayLevelSequenceByName(text);
				}
				else
				{
					LevelSequencePlayer.ReplaySequenceByKey(text);
				}
			}
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(data.GetNeedWarn() && !data.GetIsFetterData() && text == null);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(10);
			if (item2 != null)
			{
				item2.SetUIActive(data.GetNeedWarn() && !data.GetIsFetterData());
			}
		}
	}

	private void RefreshActiveStateItem(VisionDetailDesc data)
	{
		GetItem(0).SetUIActive(data.NeedActiveState || data.GetNeedWarn());
	}

	private void RefreshActiveContentItem(VisionDetailDesc data)
	{
		if (data.NeedActiveState)
		{
			GetItem(2).SetUIActive(data.GreenActiveState);
		}
		else if (data.GetNeedWarn())
		{
			GetItem(2).SetUIActive(false);
		}
	}

	private void RefreshNoneItem(VisionDetailDesc data)
	{
		if (data.GreenActiveState && !data.NewState && data.FetterId > 0)
		{
			GetItem(1).SetUIActive(false);
		}
		else if (data.GetNeedWarn() && !data.GetIsFetterData())
		{
			GetItem(1).SetUIActive(false);
		}
		else if (data.GreenActiveState && data.SkillConfig.HasValue)
		{
			GetItem(1).SetUIActive(false);
		}
		else
		{
			GetItem(1).SetUIActive(true);
		}
	}

	private void RefreshElement(VisionDetailDesc data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (data.FetterId > 0)
		{
			GetItem(5).SetUIActive(true);
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data.FetterGroupId);
			VisionFetterSuitItem.Update(fetterGroupById);
			int num = ((data.FetterData.ActiveFetterGroupNum > data.FetterData.NeedActiveNum) ? data.FetterData.NeedActiveNum : data.FetterData.ActiveFetterGroupNum);
			if (data.EquipOverNeed)
			{
				num = data.FetterData.ActiveFetterGroupNum;
			}
			string text = StringUtils.Format("({0}/{1})", new string[2]
			{
				num.ToString(),
				data.FetterData.NeedActiveNum.ToString()
			});
			string text2 = "EBE5D7FF";
			text2 = ((!data.FetterData.ActiveState) ? "F9FFFF6F" : "E0D799FF");
			GetText(9).SetText(text, true);
			((UUIItem)GetText(9)).SetColor(FColor.FromHex(text2));
		}
		else
		{
			GetItem(5).SetUIActive(false);
		}
	}

	private void RefreshContent(VisionDetailDesc data)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		if (data.GetNeedWarn() && data.FetterId <= 0)
		{
			UUIText text = GetText(6);
			GetItem(8).SetUIActive(false);
			((UUIItem)text).SetUIActive(true);
			((UUIItem)GetText(4)).SetUIActive(false);
			((UUIItem)text).SetColor(FColor.FromHex("F9FFFF6F"));
			string textStringId = (data.EquipSameMonster ? "SameVisionNoCountValue" : "OverNeedWarnText");
			LguiUtil.Instance.SetLocalTextNew(text, textStringId);
			return;
		}
		bool ifSimpleState = PhantomBattleModel.Instance.GetIfSimpleState(1);
		ifSimpleState = !ifSimpleState;
		if (data.DoNotNeedCheckSimplyState)
		{
			ifSimpleState = true;
		}
		if (data.FetterId > 0)
		{
			PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(data.FetterId);
			string text2 = ConfigMultiTextLang.GetLocalTextNew(phantomFetterById.Name, (string)null) ?? "";
			GetText(4).SetText(text2, true);
			if (ifSimpleState)
			{
				if (StringUtils.IsEmpty(phantomFetterById.SimplyEffectDesc))
				{
					GetText(6).SetText("", true);
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(GetText(6), phantomFetterById.SimplyEffectDesc);
				}
			}
			else
			{
				int effectDescriptionParamLength = phantomFetterById.EffectDescriptionParamLength;
				object[] array = new object[effectDescriptionParamLength];
				for (int i = 0; i < effectDescriptionParamLength; i++)
				{
					array[i] = phantomFetterById.EffectDescriptionParam(i);
				}
				LguiUtil.Instance.SetLocalTextNew(GetText(6), phantomFetterById.EffectDescription, array);
			}
			((UUIItem)GetText(4)).SetUIActive(true);
			((UUIItem)GetText(6)).SetUIActive(true);
			if (data.GetNeedCheckChangeColor())
			{
				string text3 = "EBE5D7FF";
				text3 = ((!data.FetterData.ActiveState) ? "F9FFFF6F" : "E0D799FF");
				((UUIItem)GetText(4)).SetColor(FColor.FromHex(text3));
				((UUIItem)GetText(6)).SetColor(FColor.FromHex(text3));
			}
		}
		else
		{
			if (!data.SkillConfig.HasValue)
			{
				return;
			}
			PhantomSkill value;
			if (ifSimpleState)
			{
				value = data.SkillConfig.Value;
				if (StringUtils.IsEmpty(value.SimplyDescription))
				{
					GetText(6).SetText("", true);
				}
				else
				{
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text4 = GetText(6);
					value = data.SkillConfig.Value;
					instance.SetLocalTextNew(text4, value.SimplyDescription);
				}
			}
			else
			{
				PhantomBattleConfig instance2 = PhantomBattleConfig.Instance;
				value = data.SkillConfig.Value;
				string[] phantomSkillDescExBySkillIdAndQuality = instance2.GetPhantomSkillDescExBySkillIdAndQuality(value.Id, data.Quality);
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text5 = GetText(6);
				value = data.SkillConfig.Value;
				instance3.SetLocalTextNew(text5, value.DescriptionEx, phantomSkillDescExBySkillIdAndQuality);
			}
			GetItem(8).SetUIActive(false);
			((UUIItem)GetText(6)).SetUIActive(true);
			if (data.GetNeedCheckChangeColor())
			{
				string text6 = "F9FFFF6F";
				if (data.IfMainPosition)
				{
					text6 = "E0D799FF";
				}
				((UUIItem)GetText(6)).SetColor(FColor.FromHex(text6));
			}
		}
	}

	protected override void OnBeforeHide()
	{
		LevelSequencePlayer.StopCurrentSequence();
	}
}
