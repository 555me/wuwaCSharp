using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class RankRoleGridItem : GridProxyAbstract<DangoAbyssRankRoleData>
{
	private class ERankRoleComponent
	{
		public const int GridItem = 0;

		public const int DangoTexture = 1;

		public const int PosTexture = 2;

		public const int QualityItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RankRoleGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RankRoleGridItem rankRoleGridItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0106;
					}
					rankRoleGridItem.ItemGrid = new SmallItemGrid();
					val2 = rankRoleGridItem.ItemGrid.CreateThenShowByActorAsync(((UActorComponent)rankRoleGridItem.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				rankRoleGridItem.DangoCircleQualityItem = new AbyssDangoCircleQualityItem();
				val2 = rankRoleGridItem.DangoCircleQualityItem.CreateByActorAsync(((UActorComponent)rankRoleGridItem.GetItem(3)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0106;
				IL_0106:
				val.GetResult();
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

	private DangoAbyssRankRoleData Data;

	private SmallItemGrid ItemGrid;

	private CharacterSmallItemGrid? CacheGridData;

	private AbyssDangoCircleQualityItem? DangoCircleQualityItem;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshPosTexture()
	{
		UUITexture texture = GetTexture(2);
		if (Data.IsEmpty)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		else if (Data != null)
		{
			((UUIItem)texture).SetUIActive(Data.IsOnline);
			if (Data.IsOnline)
			{
				string posTexture = DangoAbyssRankItemHelper.GetPosTexture(Data.Pos);
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(posTexture);
				SetTextureByPath(resourcePath, texture);
			}
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void RefreshItemGrid()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (Data.IsEmpty)
		{
			ItemGrid.SetActive(visibility: false);
			return;
		}
		ItemGrid.SetActive(visibility: true);
		RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(Data.RoleSkinId).Value;
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(value.RoleId).Value;
		if (CacheGridData == null)
		{
			CacheGridData = new CharacterSmallItemGrid
			{
				Data = null
			};
		}
		CacheGridData.ItemConfigId = value.RoleId;
		CacheGridData.SkinId = Data.RoleSkinId;
		CacheGridData.BottomTextId = "Text_LevelShow_Text";
		CacheGridData.BottomTextParameter = new object[1] { Data.RoleLevel };
		CacheGridData.ElementId = value2.ElementId;
		ItemGrid.Apply(CacheGridData);
	}

	private void RefreshDangoIcon()
	{
		if (Data.IsEmpty)
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
			return;
		}
		string text = DangoAbyssModel.Instance.GetDangoAbyssRoleData(Data.DangoId)?.GetFormationIcon() ?? "";
		if (!string.IsNullOrEmpty(text))
		{
			((UUIItem)GetTexture(1)).SetUIActive(true);
			SetTextureByPath(text, GetTexture(1));
		}
		else
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
		}
	}

	private void RefreshQualityItem()
	{
		if (Data.IsEmpty)
		{
			DangoCircleQualityItem.SetActive(visibility: false);
			return;
		}
		Dictionary<int, int> equipPluginMap = Data.GetEquipPluginMap();
		DangoCircleQualityData dangoCircleQualityData = new DangoCircleQualityData();
		dangoCircleQualityData.PluginIdMap = equipPluginMap;
		DangoCircleQualityItem.RefreshData(dangoCircleQualityData);
		DangoCircleQualityItem.SetActive(visibility: true);
	}

	public override void Refresh(DangoAbyssRankRoleData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshPosTexture();
		RefreshItemGrid();
		RefreshDangoIcon();
		RefreshQualityItem();
	}
}
