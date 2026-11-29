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

public class HonamiStoryTechnologyAreaItem : GridProxyAbstract<HonamiStoryTechAreaData>
{
	private enum EComponent
	{
		LeftSkillItem,
		TopSkillItem,
		MiddleSkillItem,
		BottomSkillItem,
		ExtraSkillItemA,
		ExtraSkillItemB,
		ExtraSkillItemC,
		line1,
		line2,
		line3,
		lineRight,
		line5,
		line6,
		line7,
		SprTopNum
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshArea_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshAreaItemAsync(obj.nodeDataList);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshArea_003Eb__0_003Ed>(ref val2, ref this);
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

		public HonamiStoryTechnologyAreaItem _003C_003E4__this;

		public List<HonamiStoryTechNodeData> nodeDataList;

		[AsyncStateMachine(typeof(_003C_003CRefreshArea_003Eb__0_003Ed))]
		internal UniTask _003CRefreshArea_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshArea_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshArea_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAreaItemAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<HonamiStoryTechNodeData> nodeDataList;

		public HonamiStoryTechnologyAreaItem _003C_003E4__this;

		private Dictionary<int, HonamiStoryTechNodeData> _003CtempMap_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryTechnologyAreaItem honamiStoryTechnologyAreaItem = _003C_003E4__this;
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
						goto IL_0233;
					}
					List<UniTask> list = new List<UniTask>();
					_003CtempMap_003E5__2 = new Dictionary<int, HonamiStoryTechNodeData>();
					List<HonamiStoryTechNodeData>.Enumerator enumerator = nodeDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryTechNodeData current = enumerator.Current;
							HonamiStoryTalent getConfig = current.GetConfig;
							int id = getConfig.Id;
							if (honamiStoryTechnologyAreaItem.NodeItemMap == null)
							{
								honamiStoryTechnologyAreaItem.NodeItemMap = new Dictionary<int, HonamiStoryTechnologyNodeItem>();
							}
							honamiStoryTechnologyAreaItem.NodeItemMap.TryGetValue(id, out HonamiStoryTechnologyNodeItem value);
							if (value == null)
							{
								value = new HonamiStoryTechnologyNodeItem();
								honamiStoryTechnologyAreaItem.NodeItemMap[id] = value;
								getConfig = current.GetConfig;
								AActor owner = ((UActorComponent)honamiStoryTechnologyAreaItem.GetItem(getConfig.IndexId - 1)).GetOwner();
								list.Add(value.CreateThenShowByActorAsync(owner));
							}
							_003CtempMap_003E5__2[id] = current;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (list.Count <= 0)
					{
						goto IL_0160;
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAreaItemAsync_003Ed__11>(ref val, ref this);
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
				goto IL_0160;
				IL_0233:
				val.GetResult();
				goto IL_023a;
				IL_023a:
				if (honamiStoryTechnologyAreaItem.NodeItemMap != null)
				{
					Dictionary<int, HonamiStoryTechnologyNodeItem>.ValueCollection.Enumerator enumerator2 = honamiStoryTechnologyAreaItem.NodeItemMap.Values.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							HonamiStoryTechnologyNodeItem current2 = enumerator2.Current;
							honamiStoryTechnologyAreaItem.OnAfterRefreshOneNode?.Invoke(current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				goto end_IL_000e;
				IL_0160:
				List<UniTask> list2 = new List<UniTask>();
				Dictionary<int, HonamiStoryTechNodeData>.Enumerator enumerator3 = _003CtempMap_003E5__2.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						KeyValuePair<int, HonamiStoryTechNodeData> current3 = enumerator3.Current;
						if (honamiStoryTechnologyAreaItem.NodeItemMap != null)
						{
							HonamiStoryTechnologyNodeItem honamiStoryTechnologyNodeItem = honamiStoryTechnologyAreaItem.NodeItemMap[current3.Key];
							HonamiStoryTechNodeData value2 = current3.Value;
							list2.Add(honamiStoryTechnologyNodeItem.RefreshNodeAsyncByData(value2));
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (list2.Count > 0)
				{
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAreaItemAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0233;
				}
				goto IL_023a;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtempMap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtempMap_003E5__2 = null;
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

	private const string ROME_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}";

	private Dictionary<int, HonamiStoryTechnologyNodeItem>? NodeItemMap;

	public Action<HonamiStoryTechnologyNodeItem>? OnAfterRefreshOneNode;

	public Dictionary<int, HonamiStoryTechnologyNodeItem>? GetNodeItemMap => NodeItemMap;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(14, typeof(UUISprite)),
			(10, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		NodeItemMap = new Dictionary<int, HonamiStoryTechnologyNodeItem>();
	}

	protected override void OnBeforeDestroy()
	{
		NodeItemMap = null;
	}

	public override void Refresh(HonamiStoryTechAreaData areaData, bool isSelected, int gridIndex)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		List<int> nodeIds = areaData.NodeIds;
		string text = (gridIndex + 1).ToString();
		UUISprite sprite = GetSprite(14);
		string path = StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}", new string[2] { text, text });
		SetSpriteByPath(path, sprite, setSize: true);
		List<int> list = new List<int>();
		List<HonamiStoryTechNodeData> list2 = new List<HonamiStoryTechNodeData>();
		foreach (int item in nodeIds)
		{
			HonamiStoryTechNodeData techNodeData = HonamiStoryModel.Instance.GetTechNodeData(item);
			if (techNodeData != null)
			{
				HonamiStoryTalent getConfig = techNodeData.GetConfig;
				list.Add(getConfig.IndexId);
				list2.Add(techNodeData);
			}
		}
		for (int i = 0; i <= 6; i++)
		{
			bool uIActive = list.Contains(i + 1);
			GetItem(i).SetUIActive(uIActive);
		}
		RefreshArea(list2);
	}

	public void RefreshArea(List<HonamiStoryTechNodeData> nodeDataList)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.nodeDataList = nodeDataList;
		UiAsyncTask task = new UiAsyncTask("RefreshArea", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CRefreshArea_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass10_0._003C_003CRefreshArea_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CRefreshArea_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshAreaItemAsync_003Ed__11))]
	private UniTask RefreshAreaItemAsync(List<HonamiStoryTechNodeData> nodeDataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAreaItemAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nodeDataList = nodeDataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAreaItemAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseLineRight()
	{
		GetItem(10).SetUIActive(false);
	}
}
