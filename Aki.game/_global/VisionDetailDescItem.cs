using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Phantom.Vision.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionDetailDescItem : UiPanelBase
{
	private class EVisionDetailDescItem
	{
		public const int TitleText = 0;

		public const int ContentItem = 1;

		public const int ContentTextOne = 2;

		public const int ContentTextTwo = 3;

		public const int EmptyItem = 4;

		public const int TitleParent = 5;

		public const int EmptyText = 6;

		public const int EmptyContentItem = 7;

		public const int EmptyContentText = 8;

		public const int ElementItem = 9;

		public const int SuitElementItem = 10;

		public const int SuitText = 11;

		public const int TitleContentParent = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailDescItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionDetailDescItem visionDetailDescItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visionDetailDescItem.CreateByActorAsync(((UActorComponent)visionDetailDescItem.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__5>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionDetailDescItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionDetailDescItem visionDetailDescItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionDetailDescItem.VisionFetterSuitItem = new VisionFetterSuitItem(visionDetailDescItem.GetItem(10));
					UniTask val = visionDetailDescItem.VisionFetterSuitItem.Init();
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
				visionDetailDescItem.VisionFetterSuitItem.SetActive(visibility: true);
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

	private readonly UUIItem? SourceItem;

	protected VisionDetailDesc? Data;

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public VisionDetailDescItem(UUIItem actor)
	{
		SourceItem = actor;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__5))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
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

	public void Update(VisionDetailDesc data)
	{
		Data = data;
		RefreshTitle(data);
		RefreshContent(data);
		RefreshEmpty(data);
		RefreshTitleItem(data);
		RefreshEmptyText(data);
		RefreshEmptyContentItem(data);
		RefreshElement(data);
	}

	private void RefreshTitle(VisionDetailDesc data)
	{
		GetText(0).SetText(data.Title, true);
	}

	private void RefreshContent(VisionDetailDesc data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		bool ifSimpleState = PhantomBattleModel.Instance.GetIfSimpleState(1);
		if (data.FetterId > 0)
		{
			PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(data.FetterId);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(phantomFetterById.Name, (string)null);
			GetText(2).SetText(localTextNew ?? "", true);
			if (ifSimpleState)
			{
				if (StringUtils.IsEmpty(phantomFetterById.SimplyEffectDesc))
				{
					GetText(3).SetText("", true);
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(GetText(3), phantomFetterById.SimplyEffectDesc);
				}
			}
			else
			{
				int effectDescriptionParamLength = phantomFetterById.EffectDescriptionParamLength;
				string[] array = new string[effectDescriptionParamLength];
				for (int i = 0; i < effectDescriptionParamLength; i++)
				{
					array[i] = phantomFetterById.EffectDescriptionParam(i);
				}
				LguiUtil.Instance.SetLocalTextNew(GetText(3), phantomFetterById.EffectDescription, array);
			}
			GetItem(12).SetUIActive(true);
			((UUIItem)GetText(2)).SetUIActive(true);
			((UUIItem)GetText(3)).SetUIActive(true);
		}
		else
		{
			if (!data.SkillConfig.HasValue)
			{
				return;
			}
			PhantomSkill value = data.SkillConfig.Value;
			if (ifSimpleState)
			{
				if (StringUtils.IsEmpty(value.SimplyDescription))
				{
					GetText(3).SetText("", true);
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(GetText(3), value.SimplyDescription);
				}
			}
			else
			{
				string[] phantomSkillDescExBySkillIdAndQuality = PhantomBattleConfig.Instance.GetPhantomSkillDescExBySkillIdAndQuality(value.Id, data.Quality);
				LguiUtil.Instance.SetLocalTextNew(GetText(3), value.DescriptionEx, phantomSkillDescExBySkillIdAndQuality);
			}
			GetItem(12).SetUIActive(false);
			((UUIItem)GetText(2)).SetUIActive(false);
			((UUIItem)GetText(3)).SetUIActive(true);
		}
	}

	private void RefreshElement(VisionDetailDesc data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (data.FetterId > 0)
		{
			GetItem(9).SetUIActive(true);
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data.FetterGroupId);
			VisionFetterSuitItem.Update(fetterGroupById);
			GetText(11).SetText("", true);
		}
		else
		{
			GetItem(9).SetUIActive(false);
		}
	}

	private void RefreshEmpty(VisionDetailDesc data)
	{
		GetItem(4).SetUIActive(data.EmptyState);
	}

	private void RefreshEmptyText(VisionDetailDesc data)
	{
		GetText(6).SetText(data.EmptyText, true);
	}

	private void RefreshEmptyContentItem(VisionDetailDesc data)
	{
		bool uIActive = !StringUtils.IsEmpty(data.EmptyContentText);
		GetItem(7).SetUIActive(uIActive);
		GetText(8).SetText(data.EmptyContentText, true);
	}

	private void RefreshTitleItem(VisionDetailDesc data)
	{
		GetItem(5).SetUIActive(data.TitleItemShowState);
	}
}
