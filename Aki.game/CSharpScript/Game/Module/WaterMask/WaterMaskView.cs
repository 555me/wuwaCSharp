using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using UnrealEngine;

namespace CSharpScript.Game.Module.WaterMask;

[Controller(0)]
public class WaterMaskView : UiControllerBase
{
	private AActor? ContainerActor;

	private const int ColSpace = 300;

	private const int RowSpace = 300;

	private const float TextRotation = 30f;

	private const float TextAlpha = 0.09f;

	private const int FontSize = 40;

	private static WaterMaskView? _Instance;

	public static WaterMaskView Instance => _Instance;

	public static bool ShouldRegister()
	{
		return BaseConfigController.Instance.GetPackageConfigOrDefault("WaterMask", "false") == "true";
	}

	public bool CanOpenView()
	{
		return false;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)CreateWaterMask);
		EventSystem.Instance.Add(EEventName.SetResolution, (Action)ResolutionChange);
		EventSystem.Instance.Add(EEventName.BackLoginView, (Action)RemoveWaterMask);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnGetPlayerBasicInfo, (Action)CreateWaterMask);
		EventSystem.Instance.Remove(EEventName.SetResolution, (Action)ResolutionChange);
		EventSystem.Instance.Remove(EEventName.BackLoginView, (Action)RemoveWaterMask);
	}

	private void CreateWaterMask()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		if (ContainerActor != null)
		{
			RemoveWaterMask();
		}
		UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(ELayerType.WaterMask);
		ContainerActor = UKuroActorManager.D_SpawnActor((UObject)(object)Info.Instance.World, TSubclassOf<AActor>.op_Implicit(AUIContainerActor.StaticClass()), ref FTransformDouble.Identity, (ESpawnActorCollisionHandlingMethod)0, (AActor)null, (APawn)null, false);
		USceneComponent rootComponent = ContainerActor.RootComponent;
		UUIItem val = (UUIItem)(object)((rootComponent is UUIItem) ? rootComponent : null);
		val.SetDisplayName("WaterMaskContainer");
		UKuroStaticLibrary.SetActorPermanent(ContainerActor, true, true);
		ContainerActor.K2_AttachRootComponentTo((USceneComponent)(object)layerRootUiItem, default(FName), (EAttachLocation)0, true);
		USceneComponent rootComponent2 = ((UActorComponent)val.GetRootCanvas()).GetOwner().RootComponent;
		USceneComponent obj = ((rootComponent2 is UUIItem) ? rootComponent2 : null);
		float num = ((UUIItem)obj).widget.width % 300f / 2f;
		float num2 = ((UUIItem)obj).widget.height % 300f / 2f;
		float num3 = ((UUIItem)obj).widget.width / 2f;
		float num4 = ((UUIItem)obj).widget.height / 2f;
		int num5 = (int)Math.Ceiling(((UUIItem)obj).widget.width / 300f);
		int num6 = (int)Math.Ceiling(((UUIItem)obj).widget.height / 300f);
		string text = FunctionModel.Instance.PlayerId.ToString();
		for (int i = 0; i < num5; i++)
		{
			for (int j = 0; j < num6; j++)
			{
				AActor val2 = UKuroActorManager.D_SpawnActor((UObject)(object)Info.Instance.World, TSubclassOf<AActor>.op_Implicit(AUITextActor.StaticClass()), ref FTransformDouble.Identity, (ESpawnActorCollisionHandlingMethod)0, (AActor)null, (APawn)null, false);
				USceneComponent rootComponent3 = val2.RootComponent;
				UUIItem val3 = (UUIItem)(object)((rootComponent3 is UUIItem) ? rootComponent3 : null);
				val2.K2_AttachRootComponentTo((USceneComponent)(object)val, default(FName), (EAttachLocation)0, true);
				val3.SetDisplayName("WaterMaskText");
				UActorComponent componentByClass = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
				UActorComponent obj2 = ((componentByClass is UUIText) ? componentByClass : null);
				((UUIText)obj2).SetFontSize(40f);
				((UUIText)obj2).SetOverflowType((UITextOverflowType)0);
				((UUIItem)obj2).SetAlpha(0.09f);
				((UUIText)obj2).SetFont((ULGUIFontData_BaseObject)(object)ULGUIFontData.GetDefaultFont());
				((UUIText)obj2).SetText(text, true);
				((UUIItem)obj2).SetUIRelativeLocation(new FVector((float)(i * 300) - num3 + num, (float)(j * 300) - num4 + num2, 0f));
				FRotator val4 = new FRotator(0f, 30f, 0f);
				((UUIItem)obj2).SetUIRelativeRotation(ref val4);
				UKuroStaticLibrary.SetActorPermanent(val2, true, true);
			}
		}
	}

	private void RemoveWaterMask()
	{
		if (ContainerActor != null)
		{
			ContainerActor.K2_DestroyActor();
			ContainerActor = null;
		}
	}

	private void ResolutionChange()
	{
		RemoveWaterMask();
		CreateWaterMask();
	}

	public static WaterMaskView GetOrCreateInstance()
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
		_Instance = new WaterMaskView();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WaterMaskView()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
