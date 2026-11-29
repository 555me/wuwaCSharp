using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Kpose.Blueprint;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MonsterHandBookView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int DragItem = 1;

		public const int CollectText = 2;

		public const int CollectNumText = 3;

		public const int MonsterScrollView = 4;

		public const int MonsterItem = 5;

		public const int SortFilterItem = 6;

		public const int MonsterNameText = 7;

		public const int MonsterLevelNameText = 8;

		public const int ElementLayout = 9;

		public const int ElementItem = 10;

		public const int DesText = 11;

		public const int CheckBtn = 12;

		public const int SkinBtn = 13;

		public const int PoseLayout = 14;

		public const int PoseItem = 15;

		public const int UnLockItem = 16;

		public const int NoneItem = 17;

		public const int LeftItem = 18;

		public const int NoneAText = 19;

		public const int NoneBText = 20;

		public const int BackCheckBtn = 21;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonsterHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonsterHandBookView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals26.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals26.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e7;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_016b:
					val.GetResult();
					CS_0024_003C_003E8__locals26.VisionCameraInputItem = new VisionCameraInputItem();
					val2 = CS_0024_003C_003E8__locals26.VisionCameraInputItem.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_01e7;
					IL_009a:
					val.GetResult();
					CS_0024_003C_003E8__locals26.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals26.CloseMe();
					});
					CS_0024_003C_003E8__locals26.CaptionItem.SetTitleByTextIdAndArgNew("HandBookEntrance_0_Name");
					CS_0024_003C_003E8__locals26.CaptionItem.SetHelpBtnActive(state: false);
					CS_0024_003C_003E8__locals26.MonsterBaseItem = new MonsterHandBookDynamicItem();
					CS_0024_003C_003E8__locals26.MonsterGenericLayout = new DynamicScrollView<MonsterHandBookItem, MonsterHandBookDynamicItem, MonsterHandBookDynamicData>(CS_0024_003C_003E8__locals26.GetUIDynScrollViewComponent(4), CS_0024_003C_003E8__locals26.GetItem(5), CS_0024_003C_003E8__locals26.MonsterBaseItem, CS_0024_003C_003E8__locals26.CreateNodeGrid);
					val2 = CS_0024_003C_003E8__locals26.MonsterGenericLayout.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_016b;
					IL_01e7:
					val.GetResult();
					CS_0024_003C_003E8__locals26.AddChild(CS_0024_003C_003E8__locals26.VisionCameraInputItem);
					CS_0024_003C_003E8__locals26.LoadingItem = new RoleModelLoadingItem();
					val2 = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals26.LoadingItem.CreateThenShowByResourceIdAsync("UiItem_Loading_Prefab", UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop)), (Action)(() =>
					{
						CS_0024_003C_003E8__locals26.LoadingItem.SetLoadingActive(value: false);
					}));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals26.FilterBtn = new FilterSortEntrance<int>(CS_0024_003C_003E8__locals26.GetItem(6), CS_0024_003C_003E8__locals26.OnFilterUpdate);
				((ULGUIBehaviour)CS_0024_003C_003E8__locals26.GetButton(21)).RootUIComp.Get().SetUIActive(false);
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

	private PopupCaptionItem? CaptionItem;

	private DynamicScrollView<MonsterHandBookItem, MonsterHandBookDynamicItem, MonsterHandBookDynamicData>? MonsterGenericLayout;

	private UUIExtendToggle? CurrentToggle;

	private FilterSortEntrance<int>? FilterBtn;

	private MonsterHandBookDynamicItem? MonsterBaseItem;

	private int BpHandle = -1;

	private RoleModelLoadingItem? LoadingItem;

	private int MeshStreamTaskId = -1;

	private VisionCameraInputItem? VisionCameraInputItem;

	private bool IsInternal;

	private int CurrentSelectedMonsterInfoId;

	private bool IsLock = true;

	private int[]? SkinList;

	private int ShowSkinIndex;

	private bool IsShowingSkin;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIDynScrollViewComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIHorizontalLayout)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUIText)),
			(21, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(12, new Action(EnterInternalView)),
			(13, new Action(OnMonsterSkinBtnClick)),
			(21, new Action(OnBackCheckBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShowImplementImplement()
	{
		RefreshCollectText();
		int[] allHandBookMonsterIdList = HandBookModel.Instance.GetAllHandBookMonsterIdList();
		FilterBtn.UpdateData(EFilterSortGroupId.MonsterHandBook, new List<int>(allHandBookMonsterIdList));
	}

	private void RefeshView()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (RefreshLockState())
		{
			return;
		}
		Nullable monsterHandBookConfigById = HandBookConfig.Instance.GetMonsterHandBookConfigById(CurrentSelectedMonsterInfoId);
		if (monsterHandBookConfigById.HasValue)
		{
			Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(CurrentSelectedMonsterInfoId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(7);
			MonsterInfo value = monsterInfoConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			HandBookConfig instance2 = HandBookConfig.Instance;
			MonsterHandBook value2 = monsterHandBookConfigById.Value;
			Nullable monsterHandBookTypeConfigById = instance2.GetMonsterHandBookTypeConfigById(value2.Type);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(8);
			object obj;
			if (!monsterHandBookTypeConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				MonsterHandBookType valueOrDefault = monsterHandBookTypeConfigById.GetValueOrDefault();
				obj = valueOrDefault.Descrtption;
			}
			if (obj == null)
			{
				obj = "";
			}
			instance3.SetLocalTextNew(text2, (string?)obj);
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text3 = GetText(11);
			value = monsterInfoConfig.Value;
			instance4.SetLocalTextNew(text3, value.DiscoveredDes);
			value2 = monsterHandBookConfigById.Value;
			RefreshSkinBtn(value2.MonsterId);
		}
	}

	private bool RefreshLockState()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(!IsLock);
		if (IsLock || CurrentSelectedMonsterInfoId == 0)
		{
			GetItem(17).SetUIActive(true);
			GetItem(16).SetUIActive(false);
			if (VisionCameraInputItem != null)
			{
				VisionCameraInputItem.SetUiActive(visibility: false);
			}
			if (IsShowingSkin)
			{
				((UUIItem)GetText(20)).SetUIActive(false);
				LguiUtil.Instance.SetLocalTextNew(GetText(19), "MonsterHandBookMonsterSkinNotHave");
			}
			else
			{
				((UUIItem)GetText(20)).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(19), "MonsterHandBookMonsterNotHave");
				((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
			}
			LoadingItem.SetLoadingActive(value: false);
			return true;
		}
		GetItem(17).SetUIActive(false);
		GetItem(16).SetUIActive(true);
		if (VisionCameraInputItem != null)
		{
			VisionCameraInputItem.SetUiActive(visibility: true);
		}
		return false;
	}

	private void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Monster);
		LguiUtil.Instance.SetLocalText(GetText(3), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			collectProgress[0],
			collectProgress[1]
		}));
	}

	private MonsterHandBookItem CreateNodeGrid(object data, UUIItem uiItem, int index)
	{
		return new MonsterHandBookItem
		{
			OnClickCallBack = OnClickMonsterItemCallBack
		};
	}

	private void OnClickMonsterItemCallBack(UUIExtendToggle toggle, int handBookId, bool isLock)
	{
		if (CurrentToggle != toggle)
		{
			UUIExtendToggle? currentToggle = CurrentToggle;
			if (currentToggle != null)
			{
				currentToggle.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		CurrentToggle = toggle;
		if (handBookId != CurrentSelectedMonsterInfoId)
		{
			IsShowingSkin = false;
			CurrentSelectedMonsterInfoId = handBookId;
			HandBookModel.Instance.CurrentSelectMonsterHandBookId = CurrentSelectedMonsterInfoId;
			DestroyVision();
			IsLock = isLock;
			if (!IsLock)
			{
				LoadVision();
			}
			RefeshView();
			ReadMonsterHandBook(handBookId);
		}
	}

	private void OnFilterUpdate(List<int> list, bool isOutSideChange, EFilterSortType OperationType)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			list2.Add(item);
		}
		if (list2 == null || list2.Count <= 0)
		{
			((ULGUIBehaviour)GetUIDynScrollViewComponent(4)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		((ULGUIBehaviour)GetUIDynScrollViewComponent(4)).RootUIComp.Get().SetUIActive(true);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (int item2 in list2)
		{
			Nullable monsterHandBookConfigById = HandBookConfig.Instance.GetMonsterHandBookConfigById(item2);
			if (monsterHandBookConfigById.HasValue)
			{
				MonsterHandBook value = monsterHandBookConfigById.Value;
				if (!dictionary.TryGetValue(value.Type, out var value2))
				{
					value2 = new List<int>();
				}
				List<int> list3 = value2;
				value = monsterHandBookConfigById.Value;
				list3.Add(value.Id);
				value = monsterHandBookConfigById.Value;
				dictionary[value.Type] = value2;
			}
		}
		List<MonsterHandBookDynamicData> list4 = new List<MonsterHandBookDynamicData>();
		foreach (KeyValuePair<int, List<int>> item3 in dictionary)
		{
			int key = item3.Key;
			List<int> value3 = item3.Value;
			MonsterHandBookDynamicData monsterHandBookDynamicData = new MonsterHandBookDynamicData();
			Nullable monsterHandBookTypeConfigById = HandBookConfig.Instance.GetMonsterHandBookTypeConfigById(key);
			object obj;
			if (!monsterHandBookTypeConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				MonsterHandBookType valueOrDefault = monsterHandBookTypeConfigById.GetValueOrDefault();
				obj = valueOrDefault.Descrtption;
			}
			if (obj == null)
			{
				obj = "";
			}
			monsterHandBookDynamicData.TitleId = (string?)obj;
			list4.Add(monsterHandBookDynamicData);
			MonsterHandBookDynamicData monsterHandBookDynamicData2 = new MonsterHandBookDynamicData();
			monsterHandBookDynamicData2.MonsterList = value3.ToArray();
			list4.Add(monsterHandBookDynamicData2);
		}
		if (list4.Count <= 0)
		{
			RefeshView();
			return;
		}
		HandBookModel.Instance.CurrentSelectMonsterHandBookId = list2[0];
		MonsterGenericLayout?.RefreshByData(list4.ToArray());
	}

	private void LoadVision()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (BpHandle != -1 || UiSceneManager.Instance.GetHandBookVision() != null)
		{
			Log.Instance.Error((ELogModule)186, (ELogAuthor)5, "怪物模型重复加载", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LoadingItem.SetLoadingActive(value: true);
		int monsterId = CurrentSelectedMonsterInfoId;
		Nullable monsterHandBookConfigById = HandBookConfig.Instance.GetMonsterHandBookConfigById(monsterId);
		if (!monsterHandBookConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)186, (ELogAuthor)5, "怪物图鉴配置不存在", new ReadOnlySpan<(string, object)>(("monsterId", (object)monsterId)));
			return;
		}
		ResourceSystem instance = ResourceSystem.Instance;
		MonsterHandBook value = monsterHandBookConfigById.Value;
		BpHandle = instance.LoadAsync<UClass>(value.HandBookBp + "_C", (Action<UClass, string>)((UClass? csClass, string _) =>
		{
			SetVisionInfo(monsterId, csClass);
		}), 100, MemoryTag);
	}

	private void SetVisionInfo(int monsterId, UClass csClass)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UiSceneManager.Instance.CreateHandBookVision(csClass);
		BP_KposeBase_C? handBookVision = UiSceneManager.Instance.GetHandBookVision();
		UiSceneManager.Instance.HideHandBookVision();
		TArray<USkeletalMesh> val = new TArray<USkeletalMesh>();
		TArray<UStaticMesh> val2 = new TArray<UStaticMesh>();
		TArray<UActorComponent> val3 = ((AActor)handBookVision).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		TArray<UActorComponent> val4 = ((AActor)handBookVision).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		if (val3 != null)
		{
			for (int i = 0; i < val3.Num(); i++)
			{
				UActorComponent val5 = val3.Get(i);
				USkeletalMeshComponent val6 = (USkeletalMeshComponent)(object)((val5 is USkeletalMeshComponent) ? val5 : null);
				((USkinnedMeshComponent)val6).SetForcedLOD(1);
				val.Add(((USkinnedMeshComponent)val6).SkeletalMesh);
			}
		}
		if (val4 != null)
		{
			for (int j = 0; j < val4.Num(); j++)
			{
				UActorComponent val7 = val4.Get(j);
				UStaticMeshComponent val8 = (UStaticMeshComponent)(object)((val7 is UStaticMeshComponent) ? val7 : null);
				val8.SetForcedLodModel(1);
				val2.Add(val8.StaticMesh);
			}
		}
		MeshStreamTaskContext meshStreamTaskContext = new MeshStreamTaskContext();
		meshStreamTaskContext.SkeletalMeshes = val;
		meshStreamTaskContext.StaticMeshes = val2;
		meshStreamTaskContext.OnTaskFinish = () =>
		{
			OnLoadFinish(monsterId);
		};
		MeshStreamTaskId = MeshStreamController.Instance.AddMeshStreamTask(meshStreamTaskContext);
	}

	private void OnLoadFinish(int monsterId)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		UiCameraLogicComponent uiCameraComponent = UiCameraModel.Instance.GetOrCreateCamera().GetUiCameraComponent<UiCameraLogicComponent>();
		BP_KposeBase_C handBookVision = UiSceneManager.Instance.GetHandBookVision();
		if (handBookVision == null)
		{
			Log.Instance.Error((ELogModule)186, (ELogAuthor)5, "声骸模型为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (handBookVision.CameraArmLength <= 0)
		{
			Log.Instance.Error((ELogModule)186, (ELogAuthor)5, "相机臂长配置为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable monsterHandBookConfigById = HandBookConfig.Instance.GetMonsterHandBookConfigById(monsterId);
		if (monsterHandBookConfigById.HasValue)
		{
			UiCameraModel instance = UiCameraModel.Instance;
			MonsterHandBook value = monsterHandBookConfigById.Value;
			instance.PushCameraHandleByHandleName(value.HandBookCamera, blend: false, playSequence: false);
			uiCameraComponent?.SetArmLength(handBookVision.CameraArmLength);
			UiSceneManager.Instance.ShowHandBookVision();
			handBookVision?.PlayStart();
			LoadingItem?.SetLoadingActive(value: false);
		}
	}

	private void DestroyVision()
	{
		if (BpHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(BpHandle);
			BpHandle = -1;
		}
		if (MeshStreamTaskId != -1)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(MeshStreamTaskId);
			MeshStreamTaskId = -1;
		}
		if (UiSceneManager.Instance.GetHandBookVision() != null)
		{
			UiSceneManager.Instance.DestroyHandBookVision();
		}
	}

	protected override void OnBeforeDestroy()
	{
		DestroyVision();
		LoadingItem.Destroy();
	}

	private void EnterInternalView()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (IsInternal)
		{
			return;
		}
		UiViewSequence?.PlaySequence("On");
		((ULGUIBehaviour)GetButton(21)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
		if (CaptionItem != null)
		{
			CaptionItem.SetCloseBtnActive(state: false);
		}
		IsInternal = true;
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraBlendComponent blendComponent = orCreateCamera.GetUiCameraComponent<UiCameraBlendComponent>();
		Nullable monsterHandBookConfigById = HandBookConfig.Instance.GetMonsterHandBookConfigById(CurrentSelectedMonsterInfoId);
		if (!monsterHandBookConfigById.HasValue)
		{
			return;
		}
		MonsterInfoConfig instance = MonsterInfoConfig.Instance;
		MonsterHandBook value = monsterHandBookConfigById.Value;
		Nullable bodyTypeConfig = instance.GetMonsterBodyTypeConfig(value.MonsterBodyType);
		ResourceSystem instance2 = ResourceSystem.Instance;
		MonsterBodyTypeConfig value2 = bodyTypeConfig.Value;
		instance2.LoadAsync<UCurveFloat>(value2.MoveForwardCurvePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if (curve != null)
			{
				UiCameraBlendComponent uiCameraBlendComponent = blendComponent;
				if (uiCameraBlendComponent != null)
				{
					MonsterBodyTypeConfig value3 = bodyTypeConfig.Value;
					float distance = value3.MoveForwardDistance;
					value3 = bodyTypeConfig.Value;
					uiCameraBlendComponent.DoMoveForward(distance, value3.MoveForwardDuration, curve);
				}
			}
		}), 100, MemoryTag);
		VisionCameraInputItem.CanPitchInput = true;
		RefreshInternal();
	}

	private void QuitInternalView()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInternal)
		{
			Log.Instance.Error((ELogModule)186, (ELogAuthor)5, "重复退出声骸图鉴的内部界面", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiViewSequence?.PlaySequence("Off");
		((ULGUIBehaviour)GetButton(21)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(true);
		if (CaptionItem != null)
		{
			CaptionItem.SetCloseBtnActive(state: true);
		}
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(!IsLock && (SkinList?.Length ?? 0) > 1);
		IsInternal = false;
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraLogicComponent logicComponent = orCreateCamera.GetUiCameraComponent<UiCameraLogicComponent>();
		UiCameraBlendComponent blendComponent = orCreateCamera.GetUiCameraComponent<UiCameraBlendComponent>();
		Nullable monsterHandBookConfigById = HandBookConfig.Instance.GetMonsterHandBookConfigById(CurrentSelectedMonsterInfoId);
		if (!monsterHandBookConfigById.HasValue)
		{
			return;
		}
		MonsterInfoConfig instance = MonsterInfoConfig.Instance;
		MonsterHandBook value = monsterHandBookConfigById.Value;
		Nullable bodyTypeConfig = instance.GetMonsterBodyTypeConfig(value.MonsterBodyType);
		ResourceSystem instance2 = ResourceSystem.Instance;
		MonsterBodyTypeConfig value2 = bodyTypeConfig.Value;
		instance2.LoadAsync<UCurveFloat>(value2.MoveForwardCurvePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			if (curve != null)
			{
				BP_KposeBase_C handBookVision = UiSceneManager.Instance.GetHandBookVision();
				if (handBookVision != null && ((UnrealObject)handBookVision).IsValid())
				{
					logicComponent?.SetArmLength(handBookVision.CameraArmLength);
					logicComponent?.SetArmRotationByDefaultCamera();
					UiCameraBlendComponent uiCameraBlendComponent = blendComponent;
					if (uiCameraBlendComponent != null)
					{
						MonsterBodyTypeConfig value3 = bodyTypeConfig.Value;
						uiCameraBlendComponent.StartFade(value3.MoveForwardDuration, curve);
					}
				}
			}
		}), 100, MemoryTag);
		VisionCameraInputItem.CanPitchInput = false;
		RefreshInternal();
	}

	private void RefreshInternal()
	{
		GetItem(18).SetUIActive(!IsInternal);
		GetItem(16).SetUIActive(!IsInternal);
		if (CaptionItem != null)
		{
			CaptionItem.SetUiActive(!IsInternal);
		}
	}

	private void OnMonsterSkinBtnClick()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (SkinList != null)
		{
			ShowSkinIndex++;
			if (ShowSkinIndex >= SkinList.Length)
			{
				ShowSkinIndex = 0;
			}
			IsShowingSkin = ShowSkinIndex > 0;
			PhantomItem value = PhantomBattleConfig.Instance.GetPhantomItemById(SkinList[ShowSkinIndex]).Value;
			int monsterId = value.MonsterId;
			Nullable monsterHandBookConfigByMonsterId = HandBookConfig.Instance.GetMonsterHandBookConfigByMonsterId(monsterId);
			int currentSelectedMonsterInfoId;
			MonsterHandBook val;
			if (!monsterHandBookConfigByMonsterId.HasValue)
			{
				currentSelectedMonsterInfoId = 0;
			}
			else
			{
				val = monsterHandBookConfigByMonsterId.GetValueOrDefault();
				currentSelectedMonsterInfoId = val.Id;
			}
			CurrentSelectedMonsterInfoId = currentSelectedMonsterInfoId;
			if (ShowSkinIndex == 0)
			{
				HandBookModel instance = HandBookModel.Instance;
				val = monsterHandBookConfigByMonsterId.Value;
				HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Monster, val.Id);
				IsLock = handBookInfo == null;
			}
			else
			{
				IsLock = ShowSkinIndex > 0 && !PhantomBattleModel.Instance.GetSkinIsUnlock(SkinList[ShowSkinIndex]);
			}
			DestroyVision();
			LoadingItem.SetLoadingActive(value: false);
			if (!IsLock)
			{
				LoadVision();
			}
			RefeshView();
		}
	}

	private void OnBackCheckBtnClick()
	{
		QuitInternalView();
	}

	private void RefreshSkinBtn(int monsterId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowingSkin)
		{
			return;
		}
		SkinList = null;
		if (monsterId == 0)
		{
			((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		int[] monsterSkinListByMonsterId = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(monsterId);
		if (monsterSkinListByMonsterId == null || monsterSkinListByMonsterId.Length == 0)
		{
			((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(!IsLock && monsterSkinListByMonsterId.Length > 1);
		SkinList = monsterSkinListByMonsterId;
		ShowSkinIndex = 0;
	}

	private void ReadMonsterHandBook(int handBookId)
	{
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Monster, handBookId);
		if (handBookInfo != null && !handBookInfo.IsRead)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Monster, handBookId);
		}
	}
}
