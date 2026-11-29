using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Controller(0)]
public class AndroidBackController : UiControllerBase
{
	private const int ANDROID_BACK_POINT_ID = 1;

	public bool IsLogOpen;

	private AActor? TestAndroidBack;

	private static AndroidBackController? _Instance;

	public static AndroidBackController Instance => _Instance;

	protected override bool OnInit()
	{
		if (Info.Instance.IsMobilePlatform())
		{
			IsLogOpen = true;
		}
		return true;
	}

	protected override void OnAddEvents()
	{
		InputDistributeController.Instance.BindKey("Android_Back", OnAndroidBackEvent);
	}

	protected override void OnRemoveEvents()
	{
		InputDistributeController.Instance.UnBindKey("Android_Back", OnAndroidBackEvent);
	}

	private void OnAndroidBackEvent(string keyName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			return;
		}
		if (IsLogOpen)
		{
			Log.Instance.Info((ELogModule)227, (ELogAuthor)10, "安卓返回键触发", default(ReadOnlySpan<(string, object)>));
		}
		if (UUIAndroidBackComponent.GetActiveAndroidBackComponentSize() <= 0)
		{
			HandleAndroidBackEmpty();
			return;
		}
		UUIAndroidBackComponent topActiveAndroidBack = UUIAndroidBackComponent.GetTopActiveAndroidBack();
		if (IsLogOpen)
		{
			string empty = string.Empty;
			ULGUIBPLibrary.GetFullPathOfActor((UObject)(object)GlobalData.World, ((UActorComponent)topActiveAndroidBack).GetOwner(), ref empty);
			Log.Instance.Info((ELogModule)227, (ELogAuthor)10, "触发了关闭按钮", new ReadOnlySpan<(string, object)>(("按钮的节点路径", (object)empty)));
		}
		ClickButtonInternal(topActiveAndroidBack);
	}

	private void HandleAndroidBackEmpty()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.LoginView))
		{
			if (IsLogOpen)
			{
				Log.Instance.Info((ELogModule)227, (ELogAuthor)10, "在登录界面", default(ReadOnlySpan<(string, object)>));
			}
			ConfirmBoxController.Instance.ShowExitGameConfirmBox();
		}
		else if (!UiManager.Instance.IsViewOpen(EUiViewName.BattleView))
		{
			if (IsLogOpen)
			{
				Log.Instance.Info((ELogModule)227, (ELogAuthor)10, "不在主界面", default(ReadOnlySpan<(string, object)>));
			}
		}
		else if (LoadingModel.Instance.IsLoading)
		{
			if (IsLogOpen)
			{
				Log.Instance.Info((ELogModule)227, (ELogAuthor)10, "loading界面打开", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			if (IsLogOpen)
			{
				Log.Instance.Info((ELogModule)227, (ELogAuthor)10, "当前处于主界面并且不在loading界面", default(ReadOnlySpan<(string, object)>));
			}
			ConfirmBoxController.Instance.ShowReturnLoginConfirmBox();
		}
	}

	private void ClickButtonInternal(UUIAndroidBackComponent component)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		LguiEventSystemManager.Instance.LguiEventSystemActor?.SimulateClickButton(1, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)component).RootUIComp), component.ClickPivot);
	}

	protected override bool OnClear()
	{
		UUIAndroidBackComponent.ClearAndroidBackComponent();
		return true;
	}

	public void GmTestAndroidBack()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (TestAndroidBack != null)
		{
			CloseTestAndroidBack();
			return;
		}
		UPrefabAsset val = ResourceSystem.Instance.Load<UPrefabAsset>("/Game/Aki/UI/UIResources/Common/Prefabs/UiItem_BackBtn1.UiItem_BackBtn1", "Debug");
		TestAndroidBack = ULGUIBPLibrary.LoadPrefabWithAsset((UObject)(object)GlobalData.World, val, (USceneComponent)(object)UiLayer.Instance.GetLayerRootUiItem(ELayerType.Debug));
		UActorComponent componentByClass = TestAndroidBack.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIItem) ? componentByClass : null);
		((UUIItem)obj).SetDisplayName("GmTestAndroidBack");
		((UUIItem)obj).SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		((UUIItem)obj).SetAnchorOffset(new FVector2D(0f, 0f));
		UActorComponent componentByClass2 = TestAndroidBack.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
		UActorComponent obj2 = ((componentByClass2 is UUIButtonComponent) ? componentByClass2 : null);
		UActorComponent componentByClass3 = TestAndroidBack.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIAndroidBackComponent.StaticClass()));
		UUIAndroidBackComponent val2 = (UUIAndroidBackComponent)(object)((componentByClass3 is UUIAndroidBackComponent) ? componentByClass3 : null);
		if (val2 != null)
		{
			TestAndroidBack.K2_DestroyComponent((UActorComponent)(object)val2);
		}
		((UUIButtonComponent)obj2).OnClickCallBack.Bind((Action)(() =>
		{
			Log.Instance.Info((ELogModule)227, (ELogAuthor)10, "安卓返回点击", default(ReadOnlySpan<(string, object)>));
			InputDistributeController.Instance.InputKey("Android_Back", bPress: true);
			InputDistributeController.Instance.InputKey("Android_Back", bPress: false);
		}));
		LguiUtil.Instance.SetActorIsPermanent(TestAndroidBack, isPermanent: true, hasChild: true);
	}

	private void CloseTestAndroidBack()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = TestAndroidBack.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
		((FScriptDelegate)((UUIButtonComponent)((componentByClass is UUIButtonComponent) ? componentByClass : null)).OnClickCallBack).Unbind();
		TestAndroidBack.K2_DestroyActor();
		TestAndroidBack = null;
	}

	public static AndroidBackController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AndroidBackController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AndroidBackController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
