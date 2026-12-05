using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleBackpackItem : DangoBrawlItemViewBase
{
	protected enum EComponents
	{
		ItemWeight = 11,
		PanelVfx = 16,
		UniqueWeaponItem = 17,
		SprIconMask02 = 18,
		Niagara = 19,
		FxNiagara = 20,
		FxNiagaraType1 = 21,
		FxNiagaraType2 = 22,
		SprIconMask03 = 24,
		NiagaraQualityFx = 26
	}

	public struct DangoBrawlCdSnapshot
	{
		public int StartMs;

		public int ReadyMs;

		public int FreezeRemainMs;

		public bool IsTriggerLimit;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshWeightAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBackpackItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBackpackItem dangoBrawlBattleBackpackItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				}
				if (dangoBrawlBattleBackpackItem.ItemData != null)
				{
					if (dangoBrawlBattleBackpackItem.WeightPanel != null)
					{
						goto IL_00b9;
					}
					UUIItem item = dangoBrawlBattleBackpackItem.GetItem(11);
					if (item != null && ((UActorComponent)item).GetOwner() != null)
					{
						dangoBrawlBattleBackpackItem.WeightPanel = new DangoBrawlViewCost();
						UniTask val2 = dangoBrawlBattleBackpackItem.WeightPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshWeightAsync_003Ed__48>(ref val, ref this);
							return;
						}
						goto IL_00b2;
					}
				}
				goto end_IL_000e;
				IL_00b9:
				dangoBrawlBattleBackpackItem.WeightPanel?.BindData(dangoBrawlBattleBackpackItem.ItemData.MyConfigId);
				goto end_IL_000e;
				IL_00b2:
				val.GetResult();
				goto IL_00b9;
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

	private DangoBrawlViewCost? WeightPanel;

	public Action<DangoBrawlBattleBackpackItem>? OnClickItem;

	private const int CD_TICK_INTERVAL = 50;

	private TimerHandle? CDTickHandle;

	private const float DangoBrwalCDStart = -0.2f;

	private const float DangoBrawlCDEnd = 1.2f;

	private const float MeshXBase = 15f;

	private const float MeshYBase = 1.5f;

	private const float LocationHBase = 50f;

	private const float LocationRBase = 80f;

	private float CDMaskMin;

	private float CDMaskMax;

	private int CdStartMs;

	private int CdReadyMs;

	private int FreezeRemainMs;

	private string? EffectShowHoldSeqName;

	private bool IsTriggerLimit;

	private static readonly FName RotateParamName = FNameUtil.GetDynamicFName("Rotate").Value;

	private static readonly FName ProgressParamName = FNameUtil.GetDynamicFName("Progress").Value;

	public DangoBrawlBackpackItemData? MyItemData => ItemData as DangoBrawlBackpackItemData;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((16, typeof(UUIItem)));
		ComponentRegisterInfos.Add((11, typeof(UUIItem)));
		ComponentRegisterInfos.Add((17, typeof(UUIItem)));
		ComponentRegisterInfos.Add((19, typeof(UUINiagara)));
		ComponentRegisterInfos.Add((20, typeof(UUINiagara)));
		ComponentRegisterInfos.Add((21, typeof(UUIItem)));
		ComponentRegisterInfos.Add((22, typeof(UUIItem)));
		ComponentRegisterInfos.Add((18, typeof(UUITexture)));
		ComponentRegisterInfos.Add((24, typeof(UUITexture)));
		ComponentRegisterInfos.Add((26, typeof(UUINiagara)));
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		BindClickCallbacks();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UnbindClickCallbacks();
	}

	public void RegisterFightingTickCallback()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (CDTickHandle == null)
		{
			ResetCdReady();
			CDTickHandle = DangoBrawlModel.Instance.GetBattleManager()?.RegisterFightingTickCallback(OnTickCD, 50f);
		}
	}

	public void UnregisterFightingTickCallback()
	{
		if (CDTickHandle != null)
		{
			DangoBrawlModel.Instance.GetBattleManager()?.UnregisterFightingTickCallback(CDTickHandle);
			CDTickHandle = null;
			ResetCdReady();
		}
	}

	private void ResetCdReady()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		CdStartMs = 0;
		CdReadyMs = 0;
		FreezeRemainMs = 0;
		EffectShowHoldSeqName = null;
		IsTriggerLimit = false;
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(ProgressParamName, 1.2f);
		}
		UUINiagara? uiNiagara = GetUiNiagara(20);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}

	private float MapProgress(float t)
	{
		return CDMaskMin + (CDMaskMax - CDMaskMin) * t;
	}

	private void OnTickCD(float delta)
	{
		if (CdReadyMs > 0)
		{
			if (FreezeRemainMs > 0)
			{
				int num = Math.Min((int)delta, FreezeRemainMs);
				CdStartMs += num;
				CdReadyMs += num;
				FreezeRemainMs -= num;
			}
			else
			{
				RefreshCDProgress();
			}
		}
	}

	public void RefreshOnCDChange(int nextReadyMs)
	{
		CdStartMs = (int)((DangoBrawlModel.Instance.GetBattleManager()?.FightingClock)?.FightingElapsed ?? 0f);
		CdReadyMs = nextReadyMs;
		FreezeRemainMs = 0;
		IsTriggerLimit = false;
		RefreshCDProgress();
	}

	public void OnWeaponStop(int stopMs)
	{
		if (stopMs > 0)
		{
			FreezeRemainMs += stopMs;
		}
	}

	public bool TryGetCdSnapshot(out DangoBrawlCdSnapshot snapshot)
	{
		snapshot = default;
		if (CdReadyMs <= 0 && !IsTriggerLimit)
		{
			return false;
		}
		snapshot.StartMs = CdStartMs;
		snapshot.ReadyMs = CdReadyMs;
		snapshot.FreezeRemainMs = FreezeRemainMs;
		snapshot.IsTriggerLimit = IsTriggerLimit;
		return true;
	}

	public void ApplyCdSnapshot(DangoBrawlCdSnapshot snapshot)
	{
		if (snapshot.ReadyMs > 0 || snapshot.IsTriggerLimit)
		{
			CdStartMs = snapshot.StartMs;
			CdReadyMs = snapshot.ReadyMs;
			FreezeRemainMs = snapshot.FreezeRemainMs;
			IsTriggerLimit = snapshot.IsTriggerLimit;
			RefreshCDProgress(force: true);
		}
	}

	public void OnItemEffectShow(DangoBrawlItemUIEffectData data)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ItemData.MyConfigId);
		if (!dangoBrawlItemById.HasValue)
		{
			return;
		}
		DangoBrawlItem value = dangoBrawlItemById.Value;
		bool flag = value.UIAnimShowType == 2;
		IsTriggerLimit = flag && data.IsTriggerLimit;
		value = dangoBrawlItemById.Value;
		string uIAnimSeqName = value.UIAnimSeqName;
		bool flag2 = false;
		if (!string.IsNullOrEmpty(uIAnimSeqName))
		{
			SequencePlayer?.PlayOrReplaySequenceByName(uIAnimSeqName);
			flag2 = true;
		}
		if (flag2)
		{
			EffectShowHoldSeqName = uIAnimSeqName;
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(ProgressParamName, 1.2f);
			}
		}
		else if (flag)
		{
			float num = (IsTriggerLimit ? (-0.2f) : 1.2f);
			UUITexture? texture2 = GetTexture(2);
			if (texture2 != null)
			{
				((UUIBatchGeometryRenderable)texture2).SetCustomMaterialScalarParameter(ProgressParamName, num);
			}
		}
		ApplyNiagaraType0(dangoBrawlItemById.Value);
	}

	protected override void OnEndSequenceEvent(string sequenceName)
	{
		OnEffectShowSeqEnd(sequenceName);
	}

	private void OnEffectShowSeqEnd(string sequenceName)
	{
		if (EffectShowHoldSeqName != null && !(EffectShowHoldSeqName != sequenceName))
		{
			EffectShowHoldSeqName = null;
			RefreshCDProgress();
		}
	}

	private void ApplyNiagaraType0(DangoBrawlItem itemConfig)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara fxNiagara = GetUiNiagara(20);
		if (fxNiagara == null)
		{
			return;
		}
		if (itemConfig.UINiagaraType != 0)
		{
			((UUIItem)fxNiagara).SetUIActive(false);
			return;
		}
		string text;
		FColor color;
		bool applyMeshParams;
		int locationFlag;
		if (!string.IsNullOrEmpty(itemConfig.UINiagaraPath))
		{
			text = itemConfig.UINiagaraPath;
			color = FColor.FromHex("FFFFFFFF");
			applyMeshParams = false;
			locationFlag = 0;
		}
		else
		{
			Nullable itemQualityConfigById = DangoBrawlConfig.Instance.GetItemQualityConfigById(itemConfig.Quality);
			object obj;
			DangoBrawlItemQuality valueOrDefault;
			if (!itemQualityConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = itemQualityConfigById.GetValueOrDefault();
				obj = valueOrDefault.UINiagaraPath;
			}
			text = (string)obj;
			object obj2;
			if (!itemQualityConfigById.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = itemQualityConfigById.GetValueOrDefault();
				obj2 = valueOrDefault.UINiagaraColor;
			}
			string text2 = (string)obj2;
			color = (string.IsNullOrEmpty(text2) ? FColor.FromHex("FFFFFFFF") : FColor.FromHex(text2));
			applyMeshParams = true;
			int num;
			if (!itemQualityConfigById.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = itemQualityConfigById.GetValueOrDefault();
				num = valueOrDefault.UINiagaraSize;
			}
			locationFlag = num;
		}
		if (string.IsNullOrEmpty(text))
		{
			((UUIItem)fxNiagara).SetUIActive(false);
			return;
		}
		((UUIItem)fxNiagara).SetUIActive(false);
		var (baseRow, baseCol) = DangoBrawlUtil.GetBoundSize(DangoBrawlUtil.RotatePanelPosList(ItemData.MyConfigId, EDangoBrawlRotate.Direction0));
		SetNiagaraSystemByPath(text, fxNiagara, (bool suc) =>
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			if (suc && ((UnrealObject)fxNiagara).IsValid())
			{
				if (applyMeshParams)
				{
					fxNiagara.SetNiagaraVarVector("Mesh_size", new FVector((float)baseCol * 15f, (float)baseRow * 1.5f, 0f));
					if (locationFlag != 0)
					{
						fxNiagara.SetNiagaraVarFloat("Location_R", (float)baseCol * 80f);
						fxNiagara.SetNiagaraVarFloat("Location_H", (float)baseRow * 50f);
					}
				}
				((UUIItem)fxNiagara).SetUIActive(true);
				fxNiagara.ActivateSystem(true);
			}
		});
		((UUIItem)fxNiagara).SetColor(color);
	}

	private void RefreshCDProgress(bool force = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (EffectShowHoldSeqName != null)
		{
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(ProgressParamName, 1.2f);
			}
		}
		else if (IsTriggerLimit)
		{
			UUITexture? texture2 = GetTexture(2);
			if (texture2 != null)
			{
				((UUIBatchGeometryRenderable)texture2).SetCustomMaterialScalarParameter(ProgressParamName, -0.2f);
			}
		}
		else
		{
			if (FreezeRemainMs > 0 && !force)
			{
				return;
			}
			int num = (int)((DangoBrawlModel.Instance.GetBattleManager()?.FightingClock)?.FightingElapsed ?? 0f);
			int num2 = CdReadyMs - CdStartMs;
			float num3;
			if (num2 <= 0)
			{
				num3 = 0f;
			}
			else
			{
				int num4 = CdReadyMs - num;
				if (num4 <= 0)
				{
					num3 = 0f;
					CdReadyMs = 0;
				}
				else
				{
					num3 = (float)num4 / (float)num2;
				}
			}
			UUITexture? texture3 = GetTexture(2);
			if (texture3 != null)
			{
				((UUIBatchGeometryRenderable)texture3).SetCustomMaterialScalarParameter(ProgressParamName, MapProgress(1f - num3));
			}
		}
	}

	public void RefreshOnShow(DangoBrawlBackpackItemData itemData)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		SequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
		ActivityDangoBrawlData activityDangoBrawlData = ActivityDangoBrawlController.Instance?.MyActivityData;
		if (activityDangoBrawlData != null)
		{
			BindData(activityDangoBrawlData, itemData, 136);
			RefreshView();
		}
	}

	public void BindData(ActivityDangoBrawlData actData, DangoBrawlBackpackItemData itemData, int gridSize = 0)
	{
		base.BindData(actData, itemData, gridSize);
	}

	public virtual void RefreshView()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		EDangoBrawlRotate eDangoBrawlRotate = MyItemData?.MyRotation ?? EDangoBrawlRotate.Direction0;
		RefreshIcon();
		RefreshBoundSize(eDangoBrawlRotate);
		RefreshRotation(eDangoBrawlRotate);
		RefreshShadow(eDangoBrawlRotate);
		RefreshPosition();
		UniTaskExtensions.Forget(RefreshWeightAsync());
		RefreshUniqueWeapon();
		RefreshCDMaskRange(eDangoBrawlRotate);
		RefreshQualityFx(GetItem(21), GetItem(22), GetUiNiagara(26));
		ResetCdReady();
	}

	private void RefreshCDMaskRange(EDangoBrawlRotate rotate)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		CDMaskMin = 0f;
		CDMaskMax = 1f;
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ItemData.MyConfigId);
		if (!dangoBrawlItemById.HasValue)
		{
			return;
		}
		if (rotate < EDangoBrawlRotate.Direction0)
		{
			return;
		}
		DangoBrawlItem value = dangoBrawlItemById.Value;
		if ((int)rotate >= value.CDMaskRangeLength)
		{
			return;
		}
		value = dangoBrawlItemById.Value;
		Nullable val = value.CDMaskRange((int)rotate);
		if (val.HasValue)
		{
			IntArray value2 = val.Value;
			if (value2.ArrayIntLength == 2)
			{
				value2 = val.Value;
				CDMaskMin = (float)value2.ArrayInt(0) / 100f;
				value2 = val.Value;
				CDMaskMax = (float)value2.ArrayInt(1) / 100f;
			}
		}
	}

	private void RefreshUniqueWeapon()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ItemData.MyConfigId);
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			int uIActive;
			if (!dangoBrawlItemById.HasValue)
			{
				uIActive = 0;
			}
			else
			{
				DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
				uIActive = (valueOrDefault.IsSpeItem ? 1 : 0);
			}
			item.SetUIActive((byte)uIActive != 0);
		}
	}

	private void BindClickCallbacks()
	{
		UUIDraggableComponent draggable = GetDraggable(1);
		if (draggable != null)
		{
			draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			draggable.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		}
	}

	private void UnbindClickCallbacks()
	{
		UUIDraggableComponent draggable = GetDraggable(1);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerCancelCallBack).Unbind();
		}
	}

	private void OnPointerUp(ULGUIPointerEventData? data)
	{
		if (ItemData != null)
		{
			OnClickItem?.Invoke(this);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshWeightAsync_003Ed__48))]
	private UniTask RefreshWeightAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshWeightAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshWeightAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void RefreshRotation(EDangoBrawlRotate val)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ApplyRotationToPnlRotate(val);
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(RotateParamName, (float)val * 0.25f);
		}
	}

	protected override float GetIconScale(DangoBrawlItem itemConfig)
	{
		return itemConfig.IconBattleScale;
	}

	protected override void CollectIconTextures(List<UUITexture> textures)
	{
		base.CollectIconTextures(textures);
		UUITexture texture = GetTexture(18);
		if (texture != null)
		{
			textures.Add(texture);
		}
		UUITexture texture2 = GetTexture(24);
		if (texture2 != null)
		{
			textures.Add(texture2);
		}
	}

	public UUIItem GetCenterItem()
	{
		return RootItem;
	}

	static DangoBrawlBattleBackpackItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
