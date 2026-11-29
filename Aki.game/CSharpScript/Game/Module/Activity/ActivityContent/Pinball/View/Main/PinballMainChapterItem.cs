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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public class PinballMainChapterItem : UiPanelBase, IPinballChapterItem
{
	private enum EComponent
	{
		BtnChapter,
		BgIcon,
		TexBg,
		TexDecoration,
		TexArtName,
		LockItem,
		TxtName,
		ProgressLayout,
		ProgressItem,
		RedDotItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockTweenAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballMainChapterItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballMainChapterItem pinballMainChapterItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballMainChapterItem.SeqPlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockTweenAsync_003Ed__18>(ref val2, ref this);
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

	public Action<PinballChapterData, List<PinballLevelRecordData>>? OnClickChapterBack;

	public Action<string, string, int>? OnPointerEnterChapterBack;

	private PinballChapterData? ChapterData;

	private List<PinballLevelRecordData> LevelDataList = new List<PinballLevelRecordData>();

	private LevelSequencePlayer? SeqPlayer;

	private UUIEffectOutline? ExtraEffectOutline;

	private GenericLayout<PinballMainChapterProgressItem, PinballLevelRecordData>? ProgressLayout;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnChapterClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(7);
		Func<PinballMainChapterProgressItem> gridProxyCreateFunction = InitProgressItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		ProgressLayout = new GenericLayout<PinballMainChapterProgressItem, PinballLevelRecordData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		SeqPlayer = new LevelSequencePlayer(RootItem);
		UActorComponent componentByClass = ((UActorComponent)GetText(6)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectOutline.StaticClass()));
		UUIEffectOutline extraEffectOutline = (UUIEffectOutline)(object)((componentByClass is UUIEffectOutline) ? componentByClass : null);
		ExtraEffectOutline = extraEffectOutline;
		GetButton(0).OnPointEnterCallBack.Bind((Action)OnPointerEnter);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetButton(0).OnPointEnterCallBack).Unbind();
	}

	public UUIItem? GetChapterButtonUiItem()
	{
		UUIButtonComponent button = GetButton(0);
		if (button == null)
		{
			return null;
		}
		AActor owner = ((UActorComponent)button).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		if (obj == null)
		{
			return null;
		}
		return ((AUIBaseActor)obj).GetUIItem();
	}

	private EPinballChapterLevelLockStatus GetChapterLockStatus(int chapterId)
	{
		return PinballModel.Instance.ActivityData.GetChapterLockStatus(chapterId);
	}

	void IPinballChapterItem.Refresh(PinballChapterData data)
	{
		Refresh(data);
	}

	public void Refresh(PinballChapterData data, bool defaultGray = false)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballChapterConfigById = PinballConfig.Instance.GetPinballChapterConfigById(data.ChapterId);
		EPinballChapterLevelLockStatus chapterLockStatus = GetChapterLockStatus(data.ChapterId);
		bool flag = chapterLockStatus == EPinballChapterLevelLockStatus.Lock;
		bool flag2 = chapterLockStatus == EPinballChapterLevelLockStatus.Activated;
		UUITexture texture = GetTexture(2);
		UUITexture texture2 = GetTexture(3);
		UUITexture texture3 = GetTexture(4);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(defaultGray || !flag2);
		}
		if (texture2 != null)
		{
			((UUIBatchGeometryRenderable)texture2).SetIsGray(defaultGray || !flag2);
		}
		if (texture3 != null)
		{
			((UUIBatchGeometryRenderable)texture3).SetIsGray(defaultGray || !flag2);
		}
		PinballChapterConfig value = pinballChapterConfigById.Value;
		SetTextureByPath(value.IconBg, texture);
		value = pinballChapterConfigById.Value;
		SetTextureByPath(value.IconDecoration, texture2);
		value = pinballChapterConfigById.Value;
		SetTextureByPath(value.IconArtName, texture3);
		GetItem(5).SetUIActive(defaultGray || !flag2);
		List<PinballLevelRecordData> list = new List<PinballLevelRecordData>();
		PinballActivityData activityData = PinballModel.Instance.ActivityData;
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = pinballChapterConfigById.Value;
			if (num2 >= value.LevelListLength)
			{
				break;
			}
			value = pinballChapterConfigById.Value;
			int levelId = value.LevelList(num);
			PinballLevelRecordData levelData = activityData.GetLevelData(levelId);
			list.Add(levelData);
			num++;
		}
		SetRedDotVisible(activityData.HasNewChapterRedDot(data.ChapterId));
		ProgressLayout?.RefreshByData(list);
		string text = "";
		if (flag)
		{
			text = "???";
			ProgressLayout?.SetActive(bActive: false);
		}
		else
		{
			value = pinballChapterConfigById.Value;
			text = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			ProgressLayout?.SetActive(bActive: true);
		}
		UUIText? text2 = GetText(6);
		text2.SetText(text, true);
		value = pinballChapterConfigById.Value;
		text2.outlineColor = FColor.FromHex(value.OutlineColor);
		UUIEffectOutline? extraEffectOutline = ExtraEffectOutline;
		if (extraEffectOutline != null)
		{
			value = pinballChapterConfigById.Value;
			extraEffectOutline.SetOutlineColor(FColor.FromHex(value.ExOutlineColor));
		}
		ChapterData = data;
		LevelDataList = list;
	}

	public void SetProgressActive(bool isActive)
	{
		ProgressLayout?.SetActive(isActive);
	}

	public void SetRedDotVisible(bool isVisible)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(isVisible);
		}
	}

	public void SetGray(bool isSetGray)
	{
		UUITexture? texture = GetTexture(2);
		UUITexture texture2 = GetTexture(3);
		UUITexture texture3 = GetTexture(4);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(isSetGray);
		}
		if (texture2 != null)
		{
			((UUIBatchGeometryRenderable)texture2).SetIsGray(isSetGray);
		}
		if (texture3 != null)
		{
			((UUIBatchGeometryRenderable)texture3).SetIsGray(isSetGray);
		}
		GetItem(5).SetUIActive(isSetGray);
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockTweenAsync_003Ed__18))]
	public UniTask PlayUnlockTweenAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockTweenAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockTweenAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PinballMainChapterProgressItem InitProgressItem()
	{
		return new PinballMainChapterProgressItem();
	}

	private void OnBtnChapterClick()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (ChapterData != null && LevelDataList.Count != 0)
		{
			switch (GetChapterLockStatus(ChapterData.ChapterId))
			{
			case EPinballChapterLevelLockStatus.Lock:
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Pinball_Main_ChapterTips01", (string)null);
				string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ChapterData.UnlockTime, localTextNew);
				ScrollingTipsController.Instance.ShowTipsByText(remainTimeText);
				break;
			}
			case EPinballChapterLevelLockStatus.PreLock:
			{
				PinballChapterConfig value = PinballConfig.Instance.GetPinballChapterConfigById(ChapterData.PreChapterId).Value;
				string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
				ScrollingTipsController.Instance.ShowTipsByTextId("Pinball_Level_UnlockInfo", localTextNew2);
				break;
			}
			default:
				SetRedDotVisible(isVisible: false);
				OnClickChapterBack?.Invoke(ChapterData, LevelDataList);
				break;
			}
		}
	}

	private void OnPointerEnter()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (ChapterData == null)
		{
			return;
		}
		int chapterId = ChapterData.ChapterId;
		Nullable pinballChapterConfigById = PinballConfig.Instance.GetPinballChapterConfigById(chapterId);
		if (!pinballChapterConfigById.HasValue)
		{
			return;
		}
		PinballChapterConfig value = pinballChapterConfigById.Value;
		if (StringUtils.IsBlank(value.PlanetBg))
		{
			return;
		}
		value = pinballChapterConfigById.Value;
		if (!StringUtils.IsBlank(value.PlanetMaskBg))
		{
			Action<string, string, int>? onPointerEnterChapterBack = OnPointerEnterChapterBack;
			if (onPointerEnterChapterBack != null)
			{
				value = pinballChapterConfigById.Value;
				string planetBg = value.PlanetBg;
				value = pinballChapterConfigById.Value;
				onPointerEnterChapterBack(planetBg, value.PlanetMaskBg, chapterId);
			}
		}
	}
}
