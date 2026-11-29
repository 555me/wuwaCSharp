using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AutoAttach;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayNode(AActor? actor = null) : AutoAttachItem<ComboTimelineReplayNodeData>(actor)
{
	private enum EComponentDefine
	{
		SkillIcon,
		SuccessSprite,
		FailSprite,
		CdSprite,
		TagItem,
		TagText,
		SelectedItem,
		SkillNameText,
		HoldEffectItem,
		HotKeyItem,
		CdItem,
		IconBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateKeyAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTimelineReplayNode _003C_003E4__this;

		private InputMultiKeyItem _003CkeyComponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineReplayNode comboTimelineReplayNode = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					comboTimelineReplayNode.KeyCreationStarted = true;
					UUIItem item = comboTimelineReplayNode.GetItem(9);
					item.SetUIActive(false);
					_003CkeyComponent_003E5__2 = new InputMultiKeyItem();
					UniTask val = _003CkeyComponent_003E5__2.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateKeyAsync_003Ed__11>(ref val2, ref this);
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
				if (comboTimelineReplayNode.IsDestroyOrDestroying || comboTimelineReplayNode.WaitToDestroy)
				{
					if (!_003CkeyComponent_003E5__2.IsDestroyOrDestroying)
					{
						_003CkeyComponent_003E5__2.Destroy();
					}
				}
				else if (!_003CkeyComponent_003E5__2.IsDestroyOrDestroying)
				{
					comboTimelineReplayNode.KeyComponent = _003CkeyComponent_003E5__2;
					comboTimelineReplayNode.AddChild(_003CkeyComponent_003E5__2);
					comboTimelineReplayNode.RefreshKey(comboTimelineReplayNode.Data?.DisplayData.ActionName ?? "");
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyComponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyComponent_003E5__2 = null;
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

	private ComboTimelineReplayNodeData? Data;

	private InputMultiKeyItem? KeyComponent;

	private bool KeyCreationStarted;

	private bool Selected;

	private LevelSequencePlayer? NodeSequence;

	private readonly InputActionOrAxisKeyItem KeyDisplay = new InputActionOrAxisKeyItem();

	private void InitNodeLayout()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(6);
		UUIItem val = (UUIItem)((USceneComponent)item).GetAttachParent();
		val.SetPivot(new FVector2D(0.5f, 0.5f));
		val.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		val.SetAnchorOffsetX(0f);
		val.SetWidth(176f);
		float num = 0.64f;
		FVector val2 = new FVector(num, num, num);
		val.SetUIRelativeScale3D(ref val2);
		item.SetPivot(new FVector2D(0.5f, 0.5f));
		item.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		item.SetAnchorOffsetX(0f);
		item.SetWidth(176f);
		val2 = new FVector(1f, 1f, 1f);
		item.SetUIRelativeScale3D(ref val2);
		UUISprite? sprite = GetSprite(11);
		UUIItem val3 = (UUIItem)((USceneComponent)sprite).GetAttachParent();
		val3.SetPivot(new FVector2D(0.5f, 0.5f));
		val3.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		val3.SetAnchorOffsetX(0f);
		val3.SetWidth(176f);
		val2 = new FVector(1f, 1f, 1f);
		val3.SetUIRelativeScale3D(ref val2);
		((UUIItem)sprite).SetPivot(new FVector2D(0f, 0.5f));
		((UUIItem)sprite).SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		((UUIItem)sprite).SetAnchorOffsetX(-88f);
		((UUIItem)sprite).SetWidth(ComboTimelineReplayNodeLayout.GetBackgroundWidth(1));
		val2 = new FVector(1f, 1f, 1f);
		((UUIItem)sprite).SetUIRelativeScale3D(ref val2);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		InitNodeLayout();
		NodeSequence = new LevelSequencePlayer(GetRootItem());
	}

	[AsyncStateMachine(typeof(_003CCreateKeyAsync_003Ed__11))]
	private UniTask CreateKeyAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateKeyAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateKeyAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		NodeSequence?.Clear();
		NodeSequence = null;
		KeyComponent = null;
		Data = null;
	}

	protected override void OnAfterShow()
	{
		RefreshKey(Data?.DisplayData.ActionName ?? "");
	}

	protected override void OnRefreshItem(ComboTimelineReplayNodeData? data)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (Data != data)
		{
			Selected = false;
			NodeSequence.StopSequenceByKey("UI_Show", needEvent: false, toLastFrame: true);
		}
		Data = data;
		if (data == null)
		{
			GetItem(6).SetUIActive(false);
			KeyComponent?.SetActive(visibility: false);
			((UUIItem)GetSprite(11)).SetUIActive(false);
			GetItem(4).SetUIActive(false);
			return;
		}
		if (!KeyCreationStarted)
		{
			UniTaskExtensions.Forget(CreateKeyAsync());
		}
		UUISprite? sprite = GetSprite(11);
		((UUIItem)sprite).SetWidth(data.BackgroundWidth);
		((UUIItem)sprite).SetUIActive(data.BackgroundNodeCount > 0);
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUISprite? sprite3 = GetSprite(2);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		ComboTimelineReplayNodeDisplayData displayData = data.DisplayData;
		bool flag = !string.IsNullOrEmpty(displayData.SuperscriptTextId);
		GetItem(4).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), displayData.SuperscriptTextId);
		}
		RefreshKey(displayData.ActionName);
		TrySetSpriteByPath(string.IsNullOrEmpty(displayData.IconPath) ? null : displayData.IconPath, GetSprite(0), setSize: false);
		UUIText text = GetText(7);
		if (displayData.HasNodeNameKey)
		{
			LguiUtil.Instance.SetLocalTextNew(text, displayData.NodeName);
		}
		else if (text != null)
		{
			text.SetText(displayData.NodeName, true);
		}
		RefreshState();
	}

	private void RefreshKey(string actionName)
	{
		if (KeyComponent != null)
		{
			if (!GetActive() || string.IsNullOrEmpty(actionName))
			{
				KeyComponent.SetActive(visibility: false);
				return;
			}
			KeyDisplay.ActionOrAxisName = actionName;
			KeyComponent.RefreshByActionOrAxis(KeyDisplay);
			KeyComponent.SetActive(visibility: true);
		}
	}

	public void RefreshState()
	{
		if (Data != null)
		{
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(Data.IsPlayed);
			}
			bool num = Data.IsSelected && !Selected;
			if (Selected != Data.IsSelected)
			{
				NodeSequence.StopSequenceByKey("UI_Show", needEvent: false, toLastFrame: true);
			}
			Selected = Data.IsSelected;
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(Data.IsSelected);
			}
			if (num)
			{
				NodeSequence.PlayLevelSequenceByName("UI_Show");
			}
		}
	}

	public override void OnSelect()
	{
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}
}
