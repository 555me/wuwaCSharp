using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerModeResultItem : GridProxyAbstract<NewTowerLevelRecordPb>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewTowerLevelRecordPb data;

		public WheelTowerModeResultItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerModeResultItem wheelTowerModeResultItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0338;
				}
				Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(data.LevelId);
				if (levelConfigById.HasValue)
				{
					NewTowerLevel value = levelConfigById.Value;
					bool flag = value.Diff == 1;
					string textStringId = (flag ? "WheelTowerModeTitle_Endless" : "WheelTowerModeTitle_Normal");
					UUIText text = wheelTowerModeResultItem.GetText(1);
					LguiUtil.Instance.SetLocalTextNew(text, textStringId);
					if (text != null)
					{
						bool flag2 = flag;
						Nullable val2 = ((UUIItem)text).changeColor;
						((UUIItem)text).SetChangeColor(flag2, ref val2);
					}
					string resourceId = (flag ? "ENDLESS_TITLE_ICON" : "NORMAL_TITLE_ICON");
					wheelTowerModeResultItem.SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), wheelTowerModeResultItem.GetTexture(0));
					string resourceId2 = (flag ? "ENDLESS_TITLE_DECORATION" : "NORMAL_TITLE_DECORATION");
					wheelTowerModeResultItem.SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(resourceId2), wheelTowerModeResultItem.GetTexture(2));
					UUISprite sprite = wheelTowerModeResultItem.GetSprite(3);
					if (sprite != null)
					{
						bool flag3 = flag;
						Nullable val2 = ((UUIItem)sprite).changeColor;
						((UUIItem)sprite).SetChangeColor(flag3, ref val2);
					}
					int num2 = 0;
					IEnumerator<NewTowerTeamRecordPb> enumerator = data.NewTowerTeamRecordPbs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							NewTowerTeamRecordPb current = enumerator.Current;
							num2 += current.Score;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UUIText? text2 = wheelTowerModeResultItem.GetText(4);
					if (text2 != null)
					{
						text2.SetText(num2.ToString(), true);
					}
					EScoreLevel totalScoreLevel = WheelTowerModel.Instance.GetTotalScoreLevel(num2, flag, data.LevelId);
					Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById((int)totalScoreLevel);
					if (scoreLevelConfigById.HasValue)
					{
						NewTowerScoreLevel value2 = scoreLevelConfigById.Value;
						wheelTowerModeResultItem.SetTextureByPath(value2.Icon, wheelTowerModeResultItem.GetTexture(10));
						UUITexture? texture = wheelTowerModeResultItem.GetTexture(9);
						if (texture != null)
						{
							value2 = scoreLevelConfigById.Value;
							((UUIItem)texture).SetColor(FColor.FromHex(value2.BgColor));
						}
						UUISprite? sprite2 = wheelTowerModeResultItem.GetSprite(5);
						if (sprite2 != null)
						{
							value2 = scoreLevelConfigById.Value;
							((UUIItem)sprite2).SetColor(FColor.FromHex(value2.SquareColor));
						}
						UUISprite? sprite3 = wheelTowerModeResultItem.GetSprite(6);
						if (sprite3 != null)
						{
							value2 = scoreLevelConfigById.Value;
							((UUIItem)sprite3).SetColor(FColor.FromHex(value2.SquareColor));
						}
						UUISprite? sprite4 = wheelTowerModeResultItem.GetSprite(7);
						if (sprite4 != null)
						{
							value2 = scoreLevelConfigById.Value;
							((UUIItem)sprite4).SetColor(FColor.FromHex(value2.SquareColor));
						}
						UUISprite? sprite5 = wheelTowerModeResultItem.GetSprite(8);
						if (sprite5 != null)
						{
							value2 = scoreLevelConfigById.Value;
							((UUIItem)sprite5).SetColor(FColor.FromHex(value2.SquareColor));
						}
					}
					if (wheelTowerModeResultItem.TeamLayout != null)
					{
						UniTask val3 = wheelTowerModeResultItem.TeamLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<NewTowerTeamRecordPb>(((IEnumerable<NewTowerTeamRecordPb>)data.NewTowerTeamRecordPbs).ToArray()));
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_0338;
					}
				}
				goto end_IL_000e;
				IL_0338:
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

	private GenericLayout<WheelTowerResultTeamItem, NewTowerTeamRecordPb>? TeamLayout;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TeamLayout = new GenericLayout<WheelTowerResultTeamItem, NewTowerTeamRecordPb>((UUILayoutBase)(object)GetVerticalLayout(11), () => new WheelTowerResultTeamItem(), null, isRefreshAsync: true);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__3))]
	public override UniTask RefreshAsync(NewTowerLevelRecordPb data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
