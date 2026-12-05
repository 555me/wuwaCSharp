using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.View;

public class RegionalTerminalGroupItem : GridProxyAbstract<RegionalTerminalGroupData>
{
	public static class EComponents
	{
		public const int TexLogo = 0;

		public const int TexLogo2 = 1;

		public const int TxtName = 2;

		public const int SpriteName = 3;

		public const int LayoutGameplay = 4;

		public const int ItemGameplay = 5;

		public const int ItemSelectOn = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegionalTerminalGroupItem _003C_003E4__this;

		public RegionalTerminalGroupData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegionalTerminalGroupItem regionalTerminalGroupItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					regionalTerminalGroupItem.Data = data;
					Nullable areaTerminalGroup = RegionalTerminalConfig.Instance.GetAreaTerminalGroup(data.GroupId);
					AreaTerminalGroup value = areaTerminalGroup.Value;
					regionalTerminalGroupItem.SetTextureShowUntilLoaded(value.Icon, regionalTerminalGroupItem.GetTexture(0));
					value = areaTerminalGroup.Value;
					regionalTerminalGroupItem.SetTextureShowUntilLoaded(value.IconShadow, regionalTerminalGroupItem.GetTexture(1));
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = regionalTerminalGroupItem.GetText(2);
					value = areaTerminalGroup.Value;
					instance.SetLocalTextNew(text, value.Name);
					List<RegionalTerminalGameplayData> list = new List<RegionalTerminalGameplayData>();
					List<RegionalTerminalGameplayData>.Enumerator enumerator = regionalTerminalGroupItem.Data.GameplayDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RegionalTerminalGameplayData current = enumerator.Current;
							if (current.GetShowState())
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					list.Sort(RegionalTerminalModel.Instance.SortGameplayData);
					UniTask val = regionalTerminalGroupItem.LayoutGameplay.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__10>(ref val2, ref this);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private RegionalTerminalGroupData? Data;

	private GenericLayout<RegionalTerminalGameplayItem, RegionalTerminalGameplayData>? LayoutGameplay;

	private bool IsSelectOn;

	public Action<bool, RegionalTerminalGameplayData, int>? OnClickToggleCallBack;

	public Func<RegionalTerminalGameplayData, bool>? IsToggleSelectOnCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIGridLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LayoutGameplay = new GenericLayout<RegionalTerminalGameplayItem, RegionalTerminalGameplayData>((UUILayoutBase)(object)GetGridLayout(4), CreateGameplayItem, null, isRefreshAsync: true);
		AActor owner = ((UActorComponent)GetGridLayout(4)).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		if (obj != null)
		{
			((AUIBaseActor)obj).OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(6).SetUIActive(false);
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (sequenceName == "Start" && eventName == "Start")
		{
			LayoutGameplay?.PlayGridAnim();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__10))]
	public override UniTask RefreshAsync(RegionalTerminalGroupData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RegionalTerminalGameplayItem CreateGameplayItem()
	{
		return new RegionalTerminalGameplayItem
		{
			OnClickToggleCallBack = OnClickToggle,
			IsToggleSelectOn = IsToggleSelectOn
		};
	}

	public void RefreshFunctional()
	{
		foreach (RegionalTerminalGameplayItem layoutItem in LayoutGameplay.GetLayoutItemList())
		{
			layoutItem.RefreshFunctional();
		}
	}

	public void SetSelectOn(bool state)
	{
		if (IsSelectOn != state)
		{
			IsSelectOn = state;
			GetItem(6).SetUIActive(state);
			if (state)
			{
				LevelSequencePlayer?.PlayOrReplaySequenceByName("Select");
			}
		}
	}

	public RegionalTerminalGameplayItem? GetGameplayItem(int gameplayId)
	{
		return LayoutGameplay.GetLayoutItemByKey(gameplayId);
	}

	private void OnClickToggle(bool state, RegionalTerminalGameplayData data)
	{
		OnClickToggleCallBack?.Invoke(state, data, Data.GroupId);
	}

	private bool IsToggleSelectOn(RegionalTerminalGameplayData data)
	{
		return IsToggleSelectOnCallBack?.Invoke(data) ?? false;
	}

	public override object GetKey(RegionalTerminalGroupData data, int displayIndex)
	{
		return data.GroupId;
	}
}
