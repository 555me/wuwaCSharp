using System;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Sequence.Struct;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.LevelGamePlay.GravityFlip;
using CSharpScript.Game.LevelGamePlay.ItemInspect;
using CSharpScript.Game.LevelGamePlay.PianoGameplay;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/Sequence/PlotBlueprintFunctionLibrary.PlotBlueprintFunctionLibrary_C")]
public class PlotBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsInSequence_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SkipCurrentSequence_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __PauseSequence_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResumeSequence_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UseEnterMoveMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint inCharacter;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartPlotTs_FunctionParams
	{
		[FieldOffset(0)]
		public FString inRes;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsInPerformingPlot_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TriggerBlackSequence_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ChangePlotWeather_FunctionParams
	{
		[FieldOffset(0)]
		public int weatherId;

		[FieldOffset(4)]
		public bool isInherit;

		[FieldOffset(8)]
		public float tweenTime;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ChangePlotTimeOfDay_FunctionParams
	{
		[FieldOffset(0)]
		public bool isInherit;

		[FieldOffset(4)]
		public int startSecond;

		[FieldOffset(8)]
		public int endSecond;

		[FieldOffset(12)]
		public int tweenFrame;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ExecuteSequenceEvents_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ExecuteEntitySequenceEvents_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public int entityId;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TriggerCutChange_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OpenChapterUi_FunctionParams
	{
		[FieldOffset(0)]
		public int chapterState;

		[FieldOffset(4)]
		public int chapterId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ShowLogo_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OpenUiView_FunctionParams
	{
		[FieldOffset(0)]
		public FString maleAssetName;

		[FieldOffset(16)]
		public FString femaleAssetName;

		[FieldOffset(32)]
		public FString maleSpineName;

		[FieldOffset(48)]
		public FString femaleSpineName;

		[FieldOffset(64)]
		public bool needLoop;

		[FieldOffset(65)]
		public bool useFullscreenAdaptAnchor;

		[FieldOffset(72)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __OpenUiViewInArray_FunctionParams
	{
		[FieldOffset(0)]
		public FString maleAssetName;

		[FieldOffset(16)]
		public FString femaleAssetName;

		[FieldOffset(32)]
		public byte maleSpineArray;

		[FieldOffset(48)]
		public byte femaleSpineArray;

		[FieldOffset(64)]
		public bool useFullscreenAdaptAnchor;

		[FieldOffset(72)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PlayUiLevelSequence_FunctionParams
	{
		[FieldOffset(0)]
		public FString seqName;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __CloseUiView_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __PlaySpineAnim_FunctionParams
	{
		[FieldOffset(0)]
		public FString spineName;

		[FieldOffset(16)]
		public bool needLoop;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __PlaySpineAnimForGender_FunctionParams
	{
		[FieldOffset(0)]
		public FString maleSpineName;

		[FieldOffset(16)]
		public FString femaleSpineName;

		[FieldOffset(32)]
		public bool needLoop;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __PlaySpineAnimForGenderInArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte maleSpineArray;

		[FieldOffset(16)]
		public byte femaleSpineArray;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CloseSpineAnim_FunctionParams
	{
		[FieldOffset(0)]
		public FString spineName;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CloseSpineAnimInArray_FunctionParams
	{
		[FieldOffset(0)]
		public byte spineArray;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AdditionSeqPlay_FunctionParams
	{
		[FieldOffset(0)]
		public nint levelSequence;

		[FieldOffset(8)]
		public FName componentName;

		[FieldOffset(20)]
		public FName boneName;

		[FieldOffset(32)]
		public float frame;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AdditionSeqEnd_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OpenPlotNameView_FunctionParams
	{
		[FieldOffset(0)]
		public FString nameTextId;

		[FieldOffset(16)]
		public float durationMs;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OpenMultiTextCaption_FunctionParams
	{
		[FieldOffset(0)]
		public FString textId;

		[FieldOffset(16)]
		public float duration;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OpenArtWord2dView_FunctionParams
	{
		[FieldOffset(0)]
		public FString sequenceName;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SwitchArtWord2dMark_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __CloseArtWord2dView_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowNameInput_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AddBurstEyeRenderingMaterial_FunctionParams
	{
		[FieldOffset(0)]
		public bool isBoy;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveBurstEyeRenderingMaterial_FunctionParams
	{
		[FieldOffset(0)]
		public bool isBoy;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddInteractTagToInteractingGravityMachine_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __RemoveInteractTagFromInteractingGravityMachine_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TriggerTagToInteractingGravityMachine_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ShowBgIcon_FunctionParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public nint texture;

		[FieldOffset(16)]
		public nint obj;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BindItemInspectActor_FunctionParams
	{
		[FieldOffset(0)]
		public byte binding;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnablePlotInteract_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __EnableCameraShake_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;

		[FieldOffset(8)]
		public byte cameraShakePtr;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __NeedFlowAdaption_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __OpenCaptionImage_FunctionParams
	{
		[FieldOffset(0)]
		public FString uiPrefabId;

		[FieldOffset(16)]
		public float duration;

		[FieldOffset(24)]
		public FString uiStartAnimName;

		[FieldOffset(40)]
		public FString uiEndAnimName;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ExecutePianoSequenceEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	private const int FRAME_PER_SECOND = 30;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/Sequence/PlotBlueprintFunctionLibrary.PlotBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsInSequence()
	{
		if (PlotModel.Instance.IsInPlot)
		{
			if (PlotModel.Instance.PlotConfig.PlotLevel != EPlotLevel.LevelA)
			{
				return PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelB;
			}
			return true;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SkipCurrentSequence()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PauseSequence()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ResumeSequence()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void UseEnterMoveMode(AActor inCharacter)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StartPlotTs(string inRes)
	{
		if (PlotModel.Instance.IsInPlot && PlotModel.Instance.PlotConfig.PlotLevel != EPlotLevel.LevelD)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)17, "当前正在播放其他剧情，不允许打断", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			FlowController.Instance.StartFlowByRes(inRes);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsInPerformingPlot()
	{
		if (PlotModel.Instance != null)
		{
			if (!PlotModel.Instance.IsInInteraction)
			{
				if (PlotModel.Instance.IsInPlot)
				{
					return PlotModel.Instance.PlotConfig.PlotLevel != EPlotLevel.LevelD;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void TriggerBlackSequence()
	{
		PlotController.Instance.TriggerBlackSequence();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ChangePlotWeather(int weatherId, bool isInherit, float tweenTime)
	{
		PlotController.Instance.ChangeWeather(weatherId, isInherit, tweenTime);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ChangePlotTimeOfDay(bool isInherit, int startSecond, int endSecond, int tweenFrame)
	{
		PlotController.Instance.ChangePlotTimeOfDay(isInherit, startSecond, endSecond, tweenFrame / 30);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExecuteSequenceEvents(string key)
	{
		SequenceController.Instance.RunSequenceFrameEvents(key);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExecuteEntitySequenceEvents(string key, int entityId)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
		if (entityByPbDataId == null || !entityByPbDataId.IsInit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("id", entityId);
			instance.Error((ELogModule)109, (ELogAuthor)27, "场景引用Sequence帧事件找不到实体", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<LevelSequenceFrameEventComponent>()?.ExecuteEvent(key);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void TriggerCutChange()
	{
		SequenceController.Instance.TriggerCutChange();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenChapterUi(int chapterState, int chapterId)
	{
		GeneralLogicTreeUtil.Instance.OpenChapterViewV2(chapterState, chapterId, bSequenceCall: true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowLogo(float time)
	{
		SequenceController.Instance.ShowLogo(time);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenUiView(string maleAssetName, string femaleAssetName, string maleSpineName, string femaleSpineName, bool needLoop = true, bool useFullscreenAdaptAnchor = false)
	{
		switch (WorldLevelModel.Instance.Sex)
		{
		case 0:
			SequenceController.Instance.OpenUiView(femaleAssetName, femaleSpineName, needLoop, useFullscreenAdaptAnchor);
			break;
		case 1:
			SequenceController.Instance.OpenUiView(maleAssetName, maleSpineName, needLoop, useFullscreenAdaptAnchor);
			break;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenUiViewInArray(string maleAssetName, string femaleAssetName, ref TArray<SpineThingsInfo> maleSpineArray, ref TArray<SpineThingsInfo> femaleSpineArray, bool useFullscreenAdaptAnchor = false)
	{
		switch (WorldLevelModel.Instance.Sex)
		{
		case 0:
		{
			TArray<SpineThingsInfo> spineArray2 = femaleSpineArray;
			SequenceController.Instance.OpenUiViewForArray(femaleAssetName, spineArray2, useFullscreenAdaptAnchor);
			break;
		}
		case 1:
		{
			TArray<SpineThingsInfo> spineArray = maleSpineArray;
			SequenceController.Instance.OpenUiViewForArray(maleAssetName, spineArray, useFullscreenAdaptAnchor);
			break;
		}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PlayUiLevelSequence(string seqName)
	{
		SequenceController.Instance.PlayUiLevelSequence(seqName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CloseUiView()
	{
		SequenceController.Instance.CloseUiView();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PlaySpineAnim(string spineName, bool needLoop = true)
	{
		SequenceController.Instance.PlaySpineAnim(spineName, needLoop);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PlaySpineAnimForGender(string maleSpineName, string femaleSpineName, bool needLoop = true)
	{
		switch (WorldLevelModel.Instance.Sex)
		{
		case 0:
			SequenceController.Instance.PlaySpineAnim(femaleSpineName, needLoop);
			break;
		case 1:
			SequenceController.Instance.PlaySpineAnim(maleSpineName, needLoop);
			break;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PlaySpineAnimForGenderInArray(ref TArray<SpineThingsInfo> maleSpineArray, ref TArray<SpineThingsInfo> femaleSpineArray)
	{
		switch (WorldLevelModel.Instance.Sex)
		{
		case 0:
		{
			TArray<SpineThingsInfo> spineArray2 = femaleSpineArray;
			SequenceController.Instance.PlaySpineAnimInArray(spineArray2);
			break;
		}
		case 1:
		{
			TArray<SpineThingsInfo> spineArray = maleSpineArray;
			SequenceController.Instance.PlaySpineAnimInArray(spineArray);
			break;
		}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CloseSpineAnim(string spineName)
	{
		SequenceController.Instance.CloseSpineAnim(spineName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CloseSpineAnimInArray(ref TArray<string> spineArray)
	{
		TArray<string> spineArray2 = spineArray;
		SequenceController.Instance.CloseSpineAnimInArray(spineArray2);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AdditionSeqPlay(ULevelSequence levelSequence, FName componentName, FName boneName, float frame)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (levelSequence == null)
		{
			Log.Instance.Info((ELogModule)33, (ELogAuthor)46, "AdditionSeqPlay 没找到LevelSequence", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SequenceController.Instance.AdditionSeqPlay(levelSequence, componentName, boneName, (int)frame);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AdditionSeqEnd()
	{
		SequenceController.Instance.AdditionSeqEnd();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenPlotNameView(string nameTextId, float durationMs)
	{
		UiManager.Instance.OpenViewByPlot(EUiViewName.PlotNameView, new PlotNameViewParams
		{
			NameTextId = nameTextId,
			DurationMs = durationMs
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenMultiTextCaption(string textId, float duration)
	{
		if (string.IsNullOrEmpty(textId))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "OpenMultiTextCaption未配置textId，不打开字幕", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (duration <= 0f)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "OpenMultiTextCaption未配置有效duration，不打开字幕", new ReadOnlySpan<(string, object)>(("duration", (object)duration)));
			return;
		}
		PlotWordArtCaptionViewParams param = new PlotWordArtCaptionViewParams
		{
			TidSubtitleText = textId
		};
		UiManager.Instance.OpenViewByPlot(EUiViewName.PlotWordArtCaptionView, param, (bool success, int viewId) =>
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected Obj, but got Unknown
			if (success)
			{
				TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					UiManager.Instance.CloseViewById(viewId);
				}), duration * 1000f, (Stat)null, (string)null, true, 1f);
			}
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenArtWord2dView(string sequenceName)
	{
		if (string.IsNullOrEmpty(sequenceName))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "OpenArtWord2dView未配置sequenceName, 不打开界面", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PlotArtWord2dViewParams param = new PlotArtWord2dViewParams
		{
			SequenceName = sequenceName
		};
		UiManager.Instance.OpenViewByPlot(EUiViewName.PlotArtWord2dView, param);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SwitchArtWord2dMark()
	{
		if (!(UiManager.Instance.GetViewByName(EUiViewName.PlotArtWord2dView) is PlotArtWord2dView plotArtWord2dView))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "SwitchArtWord2dMark时界面未打开, 忽略", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			plotArtWord2dView.SwitchToNextMark();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void CloseArtWord2dView()
	{
		UiManager.Instance.CloseView(EUiViewName.PlotArtWord2dView);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowNameInput()
	{
		CreateCharacterController.TriggerInputName();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AddBurstEyeRenderingMaterial(bool isBoy)
	{
		CreateCharacterController.AddBurstEyeRenderingMaterial(isBoy);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RemoveBurstEyeRenderingMaterial(bool isBoy)
	{
		CreateCharacterController.RemoveBurstEyeRenderingMaterial(isBoy);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AddInteractTagToInteractingGravityMachine()
	{
		GravityFlipModel.Instance.GravityFlipComp?.AddInteractTag();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RemoveInteractTagFromInteractingGravityMachine()
	{
		GravityFlipModel.Instance.GravityFlipComp?.RemoveInteractTag();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void TriggerTagToInteractingGravityMachine(FGameplayTag tag)
	{
		Entity? gravityFlipEntity = GravityFlipModel.Instance.GravityFlipEntity;
		BaseTagComponent baseTagComponent = ((gravityFlipEntity != null) ? gravityFlipEntity.GetComponent<BaseTagComponent>() : null);
		int tagIdByName = GameplayTagUtils.GetTagIdByName(((object)tag.TagName/*cast due to constrained. prefix*/).ToString());
		if (baseTagComponent != null && baseTagComponent.HasTag(tagIdByName))
		{
			baseTagComponent?.RemoveTag(tagIdByName);
		}
		baseTagComponent?.AddTag(tagIdByName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowBgIcon(bool bShow, UTexture2D texture, BP_KuroMasterSeqEvent_C obj)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("ShowBgIcon", (PlotSubtitleView view) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			view.SetIconBySequence(bShow, texture, obj);
			return UniTask.CompletedTask;
		});
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void BindItemInspectActor(FMovieSceneObjectBindingID binding)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		if (curLevelSeqActor != null && ((UnrealObject)curLevelSeqActor).IsValid())
		{
			AActor spawnedActorByGuid = curLevelSeqActor.SequencePlayer.GetSpawnedActorByGuid(binding.Guid, true);
			if (spawnedActorByGuid != null && ((UnrealObject)spawnedActorByGuid).IsValid())
			{
				ItemInspectController.Instance.BindItemInspectActor(spawnedActorByGuid);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EnablePlotInteract(bool bEnable)
	{
		PlotController.Instance.PlotViewManager.EnableInteractPlot(bEnable, false, "Blueprint");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EnableCameraShake(bool bEnable, TSoftClassPtr<UMatineeCameraShake> cameraShakePtr)
	{
		SequenceController.Instance.EnableCameraShake(bEnable, cameraShakePtr);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool NeedFlowAdaption()
	{
		return GameSettingsManager.Instance.GetCurrentValue(EFunction.FlowAdaptation).HasValue;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenCaptionImage(string uiPrefabId, float duration, string uiStartAnimName, string uiEndAnimName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlotCaptionImageController.Instance.OpenAsync(uiPrefabId, duration, new IUiAnimConfig
		{
			UiStartAnimName = uiStartAnimName,
			UiEndAnimName = uiEndAnimName
		}));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExecutePianoSequenceEvent(string key)
	{
		PianoGameplayController.Instance.ExecutePianoSequenceEvent(key);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/Sequence/PlotBlueprintFunctionLibrary.PlotBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PlotBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PlotBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PlotBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_IsInSequence_Implementation(__IsInSequence_FunctionParams* __Params)
	{
		__Params->__Result = IsInSequence();
	}

	protected unsafe static void __CPPCALL_SkipCurrentSequence_Implementation(__SkipCurrentSequence_FunctionParams* __Params)
	{
		SkipCurrentSequence();
	}

	protected unsafe static void __CPPCALL_PauseSequence_Implementation(__PauseSequence_FunctionParams* __Params)
	{
		PauseSequence();
	}

	protected unsafe static void __CPPCALL_ResumeSequence_Implementation(__ResumeSequence_FunctionParams* __Params)
	{
		ResumeSequence();
	}

	protected unsafe static void __CPPCALL_UseEnterMoveMode_Implementation(__UseEnterMoveMode_FunctionParams* __Params)
	{
		UseEnterMoveMode(BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inCharacter));
	}

	protected unsafe static void __CPPCALL_StartPlotTs_Implementation(__StartPlotTs_FunctionParams* __Params)
	{
		StartPlotTs(FString.ToString((void*)(&__Params->inRes)));
	}

	protected unsafe static void __CPPCALL_IsInPerformingPlot_Implementation(__IsInPerformingPlot_FunctionParams* __Params)
	{
		__Params->__Result = IsInPerformingPlot();
	}

	protected unsafe static void __CPPCALL_TriggerBlackSequence_Implementation(__TriggerBlackSequence_FunctionParams* __Params)
	{
		TriggerBlackSequence();
	}

	protected unsafe static void __CPPCALL_ChangePlotWeather_Implementation(__ChangePlotWeather_FunctionParams* __Params)
	{
		ChangePlotWeather(__Params->weatherId, __Params->isInherit, __Params->tweenTime);
	}

	protected unsafe static void __CPPCALL_ChangePlotTimeOfDay_Implementation(__ChangePlotTimeOfDay_FunctionParams* __Params)
	{
		ChangePlotTimeOfDay(__Params->isInherit, __Params->startSecond, __Params->endSecond, __Params->tweenFrame);
	}

	protected unsafe static void __CPPCALL_ExecuteSequenceEvents_Implementation(__ExecuteSequenceEvents_FunctionParams* __Params)
	{
		ExecuteSequenceEvents(FString.ToString((void*)(&__Params->key)));
	}

	protected unsafe static void __CPPCALL_ExecuteEntitySequenceEvents_Implementation(__ExecuteEntitySequenceEvents_FunctionParams* __Params)
	{
		ExecuteEntitySequenceEvents(FString.ToString((void*)(&__Params->key)), __Params->entityId);
	}

	protected unsafe static void __CPPCALL_TriggerCutChange_Implementation(__TriggerCutChange_FunctionParams* __Params)
	{
		TriggerCutChange();
	}

	protected unsafe static void __CPPCALL_OpenChapterUi_Implementation(__OpenChapterUi_FunctionParams* __Params)
	{
		OpenChapterUi(__Params->chapterState, __Params->chapterId);
	}

	protected unsafe static void __CPPCALL_ShowLogo_Implementation(__ShowLogo_FunctionParams* __Params)
	{
		ShowLogo(__Params->time);
	}

	protected unsafe static void __CPPCALL_OpenUiView_Implementation(__OpenUiView_FunctionParams* __Params)
	{
		string maleAssetName = FString.ToString((void*)(&__Params->maleAssetName));
		string femaleAssetName = FString.ToString((void*)(&__Params->femaleAssetName));
		string maleSpineName = FString.ToString((void*)(&__Params->maleSpineName));
		string femaleSpineName = FString.ToString((void*)(&__Params->femaleSpineName));
		OpenUiView(maleAssetName, femaleAssetName, maleSpineName, femaleSpineName, __Params->needLoop, __Params->useFullscreenAdaptAnchor);
	}

	protected unsafe static void __CPPCALL_OpenUiViewInArray_Implementation(__OpenUiViewInArray_FunctionParams* __Params)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		string maleAssetName = FString.ToString((void*)(&__Params->maleAssetName));
		string femaleAssetName = FString.ToString((void*)(&__Params->femaleAssetName));
		TArray<SpineThingsInfo> maleSpineArray = new TArray<SpineThingsInfo>((nint)(&__Params->maleSpineArray), true, true);
		TArray<SpineThingsInfo> femaleSpineArray = new TArray<SpineThingsInfo>((nint)(&__Params->femaleSpineArray), true, true);
		OpenUiViewInArray(maleAssetName, femaleAssetName, ref maleSpineArray, ref femaleSpineArray, __Params->useFullscreenAdaptAnchor);
		if (maleSpineArray != null)
		{
			((UnrealProxyObject)maleSpineArray).CopyTo((nint)(&__Params->maleSpineArray), default(UScriptStructStackOnlyPtr));
		}
		if (femaleSpineArray != null)
		{
			((UnrealProxyObject)femaleSpineArray).CopyTo((nint)(&__Params->femaleSpineArray), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_PlayUiLevelSequence_Implementation(__PlayUiLevelSequence_FunctionParams* __Params)
	{
		PlayUiLevelSequence(FString.ToString((void*)(&__Params->seqName)));
	}

	protected unsafe static void __CPPCALL_CloseUiView_Implementation(__CloseUiView_FunctionParams* __Params)
	{
		CloseUiView();
	}

	protected unsafe static void __CPPCALL_PlaySpineAnim_Implementation(__PlaySpineAnim_FunctionParams* __Params)
	{
		PlaySpineAnim(FString.ToString((void*)(&__Params->spineName)), __Params->needLoop);
	}

	protected unsafe static void __CPPCALL_PlaySpineAnimForGender_Implementation(__PlaySpineAnimForGender_FunctionParams* __Params)
	{
		string maleSpineName = FString.ToString((void*)(&__Params->maleSpineName));
		string femaleSpineName = FString.ToString((void*)(&__Params->femaleSpineName));
		PlaySpineAnimForGender(maleSpineName, femaleSpineName, __Params->needLoop);
	}

	protected unsafe static void __CPPCALL_PlaySpineAnimForGenderInArray_Implementation(__PlaySpineAnimForGenderInArray_FunctionParams* __Params)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		TArray<SpineThingsInfo> maleSpineArray = new TArray<SpineThingsInfo>((nint)(&__Params->maleSpineArray), true, true);
		TArray<SpineThingsInfo> femaleSpineArray = new TArray<SpineThingsInfo>((nint)(&__Params->femaleSpineArray), true, true);
		PlaySpineAnimForGenderInArray(ref maleSpineArray, ref femaleSpineArray);
		if (maleSpineArray != null)
		{
			((UnrealProxyObject)maleSpineArray).CopyTo((nint)(&__Params->maleSpineArray), default(UScriptStructStackOnlyPtr));
		}
		if (femaleSpineArray != null)
		{
			((UnrealProxyObject)femaleSpineArray).CopyTo((nint)(&__Params->femaleSpineArray), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_CloseSpineAnim_Implementation(__CloseSpineAnim_FunctionParams* __Params)
	{
		CloseSpineAnim(FString.ToString((void*)(&__Params->spineName)));
	}

	protected unsafe static void __CPPCALL_CloseSpineAnimInArray_Implementation(__CloseSpineAnimInArray_FunctionParams* __Params)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> spineArray = new TArray<string>((nint)(&__Params->spineArray), true, true);
		CloseSpineAnimInArray(ref spineArray);
		if (spineArray != null)
		{
			((UnrealProxyObject)spineArray).CopyTo((nint)(&__Params->spineArray), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_AdditionSeqPlay_Implementation(__AdditionSeqPlay_FunctionParams* __Params)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AdditionSeqPlay(BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->levelSequence), __Params->componentName, __Params->boneName, __Params->frame);
	}

	protected unsafe static void __CPPCALL_AdditionSeqEnd_Implementation(__AdditionSeqEnd_FunctionParams* __Params)
	{
		AdditionSeqEnd();
	}

	protected unsafe static void __CPPCALL_OpenPlotNameView_Implementation(__OpenPlotNameView_FunctionParams* __Params)
	{
		OpenPlotNameView(FString.ToString((void*)(&__Params->nameTextId)), __Params->durationMs);
	}

	protected unsafe static void __CPPCALL_OpenMultiTextCaption_Implementation(__OpenMultiTextCaption_FunctionParams* __Params)
	{
		OpenMultiTextCaption(FString.ToString((void*)(&__Params->textId)), __Params->duration);
	}

	protected unsafe static void __CPPCALL_OpenArtWord2dView_Implementation(__OpenArtWord2dView_FunctionParams* __Params)
	{
		OpenArtWord2dView(FString.ToString((void*)(&__Params->sequenceName)));
	}

	protected unsafe static void __CPPCALL_SwitchArtWord2dMark_Implementation(__SwitchArtWord2dMark_FunctionParams* __Params)
	{
		SwitchArtWord2dMark();
	}

	protected unsafe static void __CPPCALL_CloseArtWord2dView_Implementation(__CloseArtWord2dView_FunctionParams* __Params)
	{
		CloseArtWord2dView();
	}

	protected unsafe static void __CPPCALL_ShowNameInput_Implementation(__ShowNameInput_FunctionParams* __Params)
	{
		ShowNameInput();
	}

	protected unsafe static void __CPPCALL_AddBurstEyeRenderingMaterial_Implementation(__AddBurstEyeRenderingMaterial_FunctionParams* __Params)
	{
		AddBurstEyeRenderingMaterial(__Params->isBoy);
	}

	protected unsafe static void __CPPCALL_RemoveBurstEyeRenderingMaterial_Implementation(__RemoveBurstEyeRenderingMaterial_FunctionParams* __Params)
	{
		RemoveBurstEyeRenderingMaterial(__Params->isBoy);
	}

	protected unsafe static void __CPPCALL_AddInteractTagToInteractingGravityMachine_Implementation(__AddInteractTagToInteractingGravityMachine_FunctionParams* __Params)
	{
		AddInteractTagToInteractingGravityMachine();
	}

	protected unsafe static void __CPPCALL_RemoveInteractTagFromInteractingGravityMachine_Implementation(__RemoveInteractTagFromInteractingGravityMachine_FunctionParams* __Params)
	{
		RemoveInteractTagFromInteractingGravityMachine();
	}

	protected unsafe static void __CPPCALL_TriggerTagToInteractingGravityMachine_Implementation(__TriggerTagToInteractingGravityMachine_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TriggerTagToInteractingGravityMachine(__Params->tag);
	}

	protected unsafe static void __CPPCALL_ShowBgIcon_Implementation(__ShowBgIcon_FunctionParams* __Params)
	{
		UTexture2D orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__Params->texture);
		BP_KuroMasterSeqEvent_C orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_KuroMasterSeqEvent_C>(__Params->obj);
		ShowBgIcon(__Params->bShow, orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe static void __CPPCALL_BindItemInspectActor_Implementation(__BindItemInspectActor_FunctionParams* __Params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		BindItemInspectActor(new FMovieSceneObjectBindingID((nint)(&__Params->binding), true, true));
	}

	protected unsafe static void __CPPCALL_EnablePlotInteract_Implementation(__EnablePlotInteract_FunctionParams* __Params)
	{
		EnablePlotInteract(__Params->bEnable);
	}

	protected unsafe static void __CPPCALL_EnableCameraShake_Implementation(__EnableCameraShake_FunctionParams* __Params)
	{
		TSoftClassPtr<UMatineeCameraShake> cameraShakePtr = new TSoftClassPtr<UMatineeCameraShake>((nint)(&__Params->cameraShakePtr), true, true);
		EnableCameraShake(__Params->bEnable, cameraShakePtr);
	}

	protected unsafe static void __CPPCALL_NeedFlowAdaption_Implementation(__NeedFlowAdaption_FunctionParams* __Params)
	{
		__Params->__Result = NeedFlowAdaption();
	}

	protected unsafe static void __CPPCALL_OpenCaptionImage_Implementation(__OpenCaptionImage_FunctionParams* __Params)
	{
		OpenCaptionImage(FString.ToString((void*)(&__Params->uiPrefabId)), uiStartAnimName: FString.ToString((void*)(&__Params->uiStartAnimName)), uiEndAnimName: FString.ToString((void*)(&__Params->uiEndAnimName)), duration: __Params->duration);
	}

	protected unsafe static void __CPPCALL_ExecutePianoSequenceEvent_Implementation(__ExecutePianoSequenceEvent_FunctionParams* __Params)
	{
		ExecutePianoSequenceEvent(FString.ToString((void*)(&__Params->key)));
	}
}
