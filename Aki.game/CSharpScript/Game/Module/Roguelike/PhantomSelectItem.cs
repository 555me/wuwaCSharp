using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomSelectItem : GridProxyAbstract<IPhantomSelectItemContextData>
{
	private class EPhantomSelectItemCom
	{
		public const int HeadTexture = 0;

		public const int NameText = 1;

		public const int DescText = 2;

		public const int AttrListLayout = 3;

		public const int AttrItem = 4;

		public const int SelfToggle = 5;

		public const int QualityBg = 6;

		public const int QualityHeadBg = 7;

		public const int AttrViewport = 8;

		public const int AttrContent = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefreshAffixEntryList_003Eb__26_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomSelectItem _003C_003E4__this;

		private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomSelectItem phantomSelectItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass26_0();
					_003C_003E8__1._003C_003E4__this = phantomSelectItem;
					UniTask val = phantomSelectItem.PhantomAttrLayout.RefreshByDataAsync(phantomSelectItem.GetPhantomAttrItemDataList());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshAffixEntryList_003Eb__26_0_003Ed>(ref val2, ref this);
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
				if (phantomSelectItem.NewUnlockAttrSet.Count > 0)
				{
					_003C_003E8__1.count = 0;
					phantomSelectItem.PhantomAttrLayout.BindLateUpdate((float _) =>
					{
						//IL_0064: Unknown result type (might be due to invalid IL or missing references)
						//IL_0082: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass26_0 obj = _003C_003E8__1;
						if (_003C_003E8__1.count == 0)
						{
							_003C_003E8__1.count++;
						}
						else
						{
							UUIItem item = _003C_003E8__1._003C_003E4__this.GetItem(8);
							UUIItem? item2 = _003C_003E8__1._003C_003E4__this.GetItem(9);
							UUIVerticalLayout layout = _003C_003E8__1._003C_003E4__this.GetVerticalLayout(3);
							float offsetY = layout.GetSpacing() + layout.GetPadding().Top;
							bool isFind = false;
							float totalHeight = layout.GetPadding().Top;
							_003C_003E8__1._003C_003E4__this.PhantomAttrLayout.GetLayoutItemList().ForEach((PhantomAttrItem phantomAttrItem) =>
							{
								if (obj._003C_003E4__this.NewUnlockAttrSet.Contains(phantomAttrItem.AffixEntry.Id.GetValueOrDefault()))
								{
									phantomAttrItem.PlayComplete();
									isFind = true;
								}
								if (!isFind)
								{
									offsetY += phantomAttrItem.GetRootItem().Height + layout.GetSpacing();
								}
								totalHeight += phantomAttrItem.GetRootItem().Height + layout.GetSpacing();
							});
							offsetY = Math.Min(val2: totalHeight - item.Height, val1: offsetY);
							item2.SetAnchorOffsetY(offsetY);
							_003C_003E8__1._003C_003E4__this.PhantomAttrLayout?.UnBindLateUpdate();
						}
					});
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public int count;

		public PhantomSelectItem _003C_003E4__this;

		internal void _003CRefreshAffixEntryList_003Eb__1(float _)
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			if (count == 0)
			{
				count++;
				return;
			}
			UUIItem item = _003C_003E4__this.GetItem(8);
			UUIItem? item2 = _003C_003E4__this.GetItem(9);
			UUIVerticalLayout layout = _003C_003E4__this.GetVerticalLayout(3);
			float offsetY = layout.GetSpacing() + layout.GetPadding().Top;
			bool isFind = false;
			float totalHeight = layout.GetPadding().Top;
			_003C_003E4__this.PhantomAttrLayout.GetLayoutItemList().ForEach((PhantomAttrItem phantomAttrItem) =>
			{
				if (_003C_003E4__this.NewUnlockAttrSet.Contains(phantomAttrItem.AffixEntry.Id.GetValueOrDefault()))
				{
					phantomAttrItem.PlayComplete();
					isFind = true;
				}
				if (!isFind)
				{
					offsetY += phantomAttrItem.GetRootItem().Height + layout.GetSpacing();
				}
				totalHeight += phantomAttrItem.GetRootItem().Height + layout.GetSpacing();
			});
			offsetY = Math.Min(val2: totalHeight - item.Height, val1: offsetY);
			item2.SetAnchorOffsetY(offsetY);
			_003C_003E4__this.PhantomAttrLayout?.UnBindLateUpdate();
		}
	}

	public RogueGainEntry RogueGainEntry;

	public GenericLayout<PhantomAttrItem, IPhantomAttrItemData> PhantomAttrLayout;

	public bool IsRaycastTarget = true;

	public HashSet<long> NewUnlockAttrSet = new HashSet<long>();

	public Func<bool, bool> CanToggleStateChange;

	private RoguelikeInfo RoguelikeInfo;

	private LevelSequencePlayer LevelSequencePlayer;

	private Action<int> ToggleStateChangeCallback;

	public PhantomSelectItem(bool isRaycastTarget = true)
	{
		IsRaycastTarget = isRaycastTarget;
	}

	public override void Refresh(IPhantomSelectItemContextData data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void Update(IPhantomSelectItemContextData data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		RogueGainEntry rogueGainEntry = data.RogueGainEntry;
		if ((int)rogueGainEntry.RoguelikeGainDataType.GetValueOrDefault() == 1)
		{
			RogueGainEntry = rogueGainEntry;
			RoguelikeInfo = data.RoguelikeInfo;
			RefreshPanel();
		}
	}

	public void SetToggleStateChangeCallback(Action<int> callback)
	{
		ToggleStateChangeCallback = callback;
	}

	public void SetToggleUnDetermined()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(5).SetToggleState((EToggleState)2, false, false, false);
	}

	public void SetToggleStateForce(bool bSelected)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (bSelected)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		else
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public void SetToggleRaycastTarget(bool isRaycastTarget)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(5)).RootUIComp.Get().SetBubbleUpToParent(isRaycastTarget);
		((UUISelectableComponent)GetExtendToggle(5)).SetSelfInteractive(isRaycastTarget);
	}

	public bool IsSelect()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(5).GetToggleState() == 1;
	}

	public UUIItem? GetSubItem()
	{
		return GetGuideUiItem("0");
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(SelfBtn));
		BtnBindInfo = list2;
	}

	private void SelfBtn(EToggleState state)
	{
		ToggleStateChangeCallback?.Invoke(RogueGainEntry.ConfigId);
	}

	protected override void OnStart()
	{
		PhantomAttrLayout = new GenericLayout<PhantomAttrItem, IPhantomAttrItemData>((UUILayoutBase)(object)GetVerticalLayout(3), CreatePhantomAttrItem);
		SetToggleRaycastTarget(IsRaycastTarget);
		GetExtendToggle(5).CanExecuteChange.Bind((Func<bool>)CanToggleStateChangeInternal);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private PhantomAttrItem CreatePhantomAttrItem()
	{
		return new PhantomAttrItem();
	}

	private bool CanToggleStateChangeInternal()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (CanToggleStateChange != null)
		{
			EToggleState toggleState = GetExtendToggle(5).GetToggleState();
			return CanToggleStateChange((int)toggleState == 1);
		}
		return true;
	}

	protected override void OnBeforeDestroy()
	{
		ToggleStateChangeCallback = null;
		((FScriptDelegate)GetExtendToggle(5).CanExecuteChange).Unbind();
	}

	public void RefreshPanel()
	{
		if (RogueGainEntry != null)
		{
			RefreshPhantom();
			RefreshAffixEntryList();
		}
	}

	private void RefreshPhantom()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(RogueGainEntry.ConfigId);
		if (roguePhantomConfig.HasValue)
		{
			UUIText? text = GetText(1);
			RoguePokemon value = roguePhantomConfig.Value;
			text.ShowTextNew(value.PokemonName);
			value = roguePhantomConfig.Value;
			SetTextureByPath(value.PokemonIcon, GetTexture(0));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			value = roguePhantomConfig.Value;
			instance.SetLocalTextNew(text2, value.PokemonSkillDesc);
			((UUIItem)GetText(2)).SetUIActive(RoguelikeModel.Instance.GetDescModel() == EDescModel.DETAIL);
			RoguelikeConfig instance2 = RoguelikeConfig.Instance;
			value = roguePhantomConfig.Value;
			Nullable rogueQualityConfigByQualityId = instance2.GetRogueQualityConfigByQualityId(value.Quality);
			if (rogueQualityConfigByQualityId.HasValue)
			{
				RogueQualityConfig value2 = rogueQualityConfigByQualityId.Value;
				SetTextureByPath(value2.PhantomBgA, GetTexture(6));
				value2 = rogueQualityConfigByQualityId.Value;
				SetTextureByPath(value2.PhantomBgB, GetTexture(7));
			}
		}
	}

	private void RefreshAffixEntryList()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("PhantomSelectItem.RefreshAffixEntryList", [AsyncStateMachine(typeof(_003C_003CRefreshAffixEntryList_003Eb__26_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshAffixEntryList_003Eb__26_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshAffixEntryList_003Eb__26_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private List<IPhantomAttrItemData> GetPhantomAttrItemDataList()
	{
		RoguelikeInfo roguelikeInfo = RoguelikeInfo;
		List<IPhantomAttrItemData> list = new List<IPhantomAttrItemData>();
		foreach (AffixEntry item2 in RogueGainEntry.AffixEntryList ?? new List<AffixEntry>())
		{
			PhantomAttrItemData item = new PhantomAttrItemData
			{
				AffixEntry = item2,
				RoguelikeInfo = roguelikeInfo
			};
			list.Add(item);
		}
		return list;
	}

	public void SetUnlockAttrSet(HashSet<long> set)
	{
		NewUnlockAttrSet = set;
	}

	public void PlaySequenceByName(string sequenceName)
	{
		LevelSequencePlayer?.PlayOrReplaySequenceByName(sequenceName);
	}
}
