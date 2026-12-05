using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerLevelUnlockPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int PnlContent = 0;

		public const int TxtWaveValue = 1;

		public const int TxtRemainTime = 2;

		public const int TxtUseTime = 3;

		public const int BtnArchiveFunc = 4;

		public const int PnlBestRecordEmpty = 5;

		public const int PnlRecordProgress = 6;

		public const int TxtRecordValue = 7;

		public const int BtnRestart = 8;

		public const int BtnStarAtRecord = 9;

		public const int BtnStar = 10;

		public const int TogTopTabItemA = 11;

		public const int TogTopTabItemB = 12;

		public const int PnlBestRecord = 13;

		public const int PnlRoleUpgrade = 14;

		public const int CG = 15;

		public const int TxtDesc = 16;

		public const int PnlRoleUpgradeEmpty = 17;

		public const int PnlRecordTabEmpty = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadVideoMaterial_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerLevelUnlockPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected Obj, but got Unknown
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerLevelUnlockPanel roleTowerLevelUnlockPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				RoleTowerLevelUnlockPanel roleTowerLevelUnlockPanel2 = _003C_003E4__this;
				roleTowerLevelUnlockPanel.CancelLoadVideoMaterial();
				if (Info.Instance.IsAndroidPlatform() && !UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName().Contains("Vulkan"))
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("M_VideoTextureMat_RectClip");
					if (string.IsNullOrEmpty(resourcePath))
					{
						Log.Instance.Error((ELogModule)133, (ELogAuthor)5, "[RoleTowerLevelUnlockPanel] 视频材质路径为空", new ReadOnlySpan<(string, object)>(("MaterialId", (object)"M_VideoTextureMat_RectClip")));
					}
					else
					{
						UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
						roleTowerLevelUnlockPanel.MaterialHandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
						{
							roleTowerLevelUnlockPanel2.MaterialHandleId = -1;
							if (material != null)
							{
								UUITexture? texture = roleTowerLevelUnlockPanel2.GetTexture(15);
								if (texture != null)
								{
									((UUIBatchGeometryRenderable)texture).SetCustomUIMaterial(material);
								}
							}
							loadPromise.TrySetResult();
						}), (EResourceLoadPriority)102, "Ui.UiVideo");
						if (roleTowerLevelUnlockPanel.MaterialHandleId >= 0)
						{
							UniTask task = loadPromise.Task;
							val = task.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadVideoMaterial_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_012f;
						}
					}
				}
				goto end_IL_000e;
				IL_012f:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerLevelUnlockPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerLevelUnlockPanel roleTowerLevelUnlockPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleTowerLevelUnlockPanel.MediaPlayer = new MediaPlayer(roleTowerLevelUnlockPanel.GetTexture(15));
					UniTask val = roleTowerLevelUnlockPanel.LoadVideoMaterial();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private int GroupId;

	private bool ShowRoleUpgrade;

	private bool HasRecord;

	private MediaPlayer? MediaPlayer;

	private int PlayingVideoLevelId;

	private int MaterialHandleId = -1;

	public void SetGroupId(int groupId)
	{
		GroupId = groupId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIExtendToggle)),
			(12, typeof(UUIExtendToggle)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickRank)),
			(8, new Action(OnClickRestart)),
			(9, new Action(OnClickStartAtSave)),
			(10, new Action(OnClickStart)),
			(11, new Action<EToggleState>(OnToggleRoleUpgrade)),
			(12, new Action<EToggleState>(OnToggleBestRecord))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		CancelLoadVideoMaterial();
		MediaPlayer?.Clear();
		MediaPlayer = null;
	}

	[AsyncStateMachine(typeof(_003CLoadVideoMaterial_003Ed__11))]
	private UniTask LoadVideoMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadVideoMaterial_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadVideoMaterial_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelLoadVideoMaterial()
	{
		if (MaterialHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(MaterialHandleId);
			MaterialHandleId = -1;
		}
	}

	public void Refresh(int levelId, bool isUnlock)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerLevelData levelState = RoleTowerModel.Instance.GetLevelState(levelId);
		bool flag = (HasRecord = levelState != null && levelState.BestPassWave > 0);
		bool flag2 = levelState?.HasSave ?? false;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (flag)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(levelState.BestPassWave.ToString(), true);
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(RoleTowerTimeUtil.Format(levelState.BestRemainTime), true);
			}
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(false);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(flag2);
		}
		if (flag2 && levelState != null)
		{
			string saveFloorName = RoleTowerModel.Instance.GetSaveFloorName(levelId);
			if (string.IsNullOrEmpty(saveFloorName))
			{
				UUIText? text4 = GetText(7);
				if (text4 != null)
				{
					text4.SetText(levelState.SaveFloorIndex.ToString(), true);
				}
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(7), saveFloorName);
			}
		}
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isUnlock && !flag2);
			}
		}
		UUIButtonComponent? button2 = GetButton(8);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(isUnlock & flag2);
			}
		}
		UUIButtonComponent? button3 = GetButton(9);
		if (button3 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button3).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(isUnlock & flag2);
			}
		}
		RefreshRoleUpgrade(levelId);
		ApplyTab(!flag);
	}

	private void RefreshRoleUpgrade(int levelId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelCfg = RoleTowerModel.Instance.GetLevelCfg(levelId);
		object obj;
		RoleTowerLevel valueOrDefault;
		if (!levelCfg.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = levelCfg.GetValueOrDefault();
			obj = valueOrDefault.VideoName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string text = (string)obj;
		object obj2;
		if (!levelCfg.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = levelCfg.GetValueOrDefault();
			obj2 = valueOrDefault.VideoPath;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		string text2 = (string)obj2;
		bool flag = !string.IsNullOrEmpty(text2);
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUITexture? texture = GetTexture(15);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUIText? text3 = GetText(16);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(flag && !string.IsNullOrEmpty(text));
		}
		if (!flag)
		{
			PlayingVideoLevelId = 0;
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(16), text);
		if (PlayingVideoLevelId != levelId)
		{
			PlayingVideoLevelId = levelId;
			MediaPlayer?.PlayVideo(text, text2, isLooping: true);
		}
	}

	private void ApplyTab(bool showRoleUpgrade)
	{
		ShowRoleUpgrade = showRoleUpgrade;
		UUIExtendToggle? extendToggle = GetExtendToggle(11);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(showRoleUpgrade ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(12);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleStateForce((EToggleState)(!showRoleUpgrade), false, false, false);
		}
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(showRoleUpgrade);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(!showRoleUpgrade);
		}
		UUIItem? item3 = GetItem(18);
		if (item3 != null)
		{
			item3.SetUIActive(!showRoleUpgrade && !HasRecord);
		}
	}

	private void OnToggleRoleUpgrade(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ApplyTab(showRoleUpgrade: true);
		}
	}

	private void OnToggleBestRecord(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ApplyTab(showRoleUpgrade: false);
		}
	}

	private void OnClickRank()
	{
		RoleTowerModel.Instance.OpenRankView(RoleTowerModel.Instance.CurSelectLevel);
	}

	private void OnClickStart()
	{
		RoleTowerModel.Instance.OpenPrepareView(RoleTowerModel.Instance.CurSelectLevel, isFromSave: false);
	}

	private void OnClickStartAtSave()
	{
		RoleTowerModel.Instance.OpenPrepareView(RoleTowerModel.Instance.CurSelectLevel, isFromSave: true);
	}

	private void OnClickRestart()
	{
		RoleTowerModel.Instance.ConfirmDeleteSaveAndRestart(RoleTowerModel.Instance.CurSelectLevel);
	}
}
