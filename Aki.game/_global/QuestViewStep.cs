using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestViewStep(EMissionItemView viewId, int stepId) : StepBaseItem(viewId, stepId)
{
	private static class EChildComponent
	{
		public const int ChildStep = 2;

		public const int HorizontalNode = 3;

		public const int PanelLine = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestViewStep _003C_003E4__this;

		private QuestViewChildStep _003Cstep_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestViewStep questViewStep = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				UUIItem? item;
				UUIItem? item2;
				UUIItem item3;
				switch (num)
				{
				default:
					val3 = ((StepBaseItem)questViewStep).OnBeforeStartAsync();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
						return;
					}
					goto IL_0078;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0124:
					val2.GetResult();
					val = _003Cstep_003E5__2.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					break;
					IL_0078:
					val2.GetResult();
					item = questViewStep.GetItem(3);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					item2 = questViewStep.GetItem(4);
					if (item2 != null)
					{
						item2.SetUIActive(true);
					}
					item3 = questViewStep.GetItem(2);
					_003Cstep_003E5__2 = new QuestViewChildStep(EMissionItemView.FirstRow, 0);
					val3 = _003Cstep_003E5__2.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner(), EStepReferenceSource.QuestView);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
						return;
					}
					goto IL_0124;
				}
				val.GetResult();
				questViewStep.ChildSteps.Add(_003Cstep_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cstep_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cstep_003E5__2 = null;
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
	private struct _003CUpdate_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BehaviorTreeViewShowData showData;

		public QuestViewStep _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<(int Count, QuestViewChildStep? LastActiveStep)> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestViewStep questViewStep = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				Awaiter<(int, QuestViewChildStep)> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				}
				if (showData != null)
				{
					questViewStep.SetActive(visibility: true);
					UniTask val3 = questViewStep.Refresh(showData, showData.MainStepInfo);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdate_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				questViewStep.SetActive(visibility: false);
				goto end_IL_000e;
				IL_0101:
				int num2;
				QuestViewChildStep questViewChildStep;
				(num2, questViewChildStep) = val2.GetResult();
				if (!questViewStep.DescribeTextVisible && num2 == 1 && questViewChildStep != null)
				{
					questViewStep.CopyStepInfo(questViewChildStep);
					questViewChildStep.SetActive(visibility: false);
					num2 = 0;
					questViewChildStep = null;
				}
				UUIItem? item = questViewStep.GetItem(3);
				if (item != null)
				{
					item.SetUIActive(questViewStep.DescribeTextVisible);
				}
				UUIItem? item2 = questViewStep.GetItem(4);
				if (item2 != null)
				{
					item2.SetUIActive(questViewStep.DescribeTextVisible || num2 > 0);
				}
				goto end_IL_000e;
				IL_009f:
				val.GetResult();
				val2 = questViewStep.UpdateChildSteps().GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, QuestViewChildStep)>, _003CUpdate_003Ed__6>(ref val2, ref this);
					return;
				}
				goto IL_0101;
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
	private struct _003CUpdateChildSteps_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(int Count, QuestViewChildStep? LastActiveStep)> _003C_003Et__builder;

		public QuestViewStep _003C_003E4__this;

		private IMissionItemViewShowData _003Cconfig_003E5__2;

		private List<UniTask> _003Cpromises_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestViewStep questViewStep = _003C_003E4__this;
			(int, QuestViewChildStep) result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026a;
				}
				UUIItem item = questViewStep.GetItem(2);
				UniTask val3;
				if (item == null)
				{
					result = (0, null);
				}
				else
				{
					_003Cconfig_003E5__2 = questViewStep.ShowData;
					if (_003Cconfig_003E5__2 != null && _003Cconfig_003E5__2.SubStepInfos != null)
					{
						int num2 = item.GetHierarchyIndex();
						_003Cpromises_003E5__3 = new List<UniTask>();
						for (int i = 0; i < _003Cconfig_003E5__2.SubStepInfos.Count; i++)
						{
							QuestViewChildStep questViewChildStep = null;
							if (questViewStep.ChildSteps.Count > i)
							{
								questViewChildStep = questViewStep.ChildSteps[i];
								continue;
							}
							UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item.GetParentAsUIItem());
							val2.SetHierarchyIndex(++num2);
							questViewChildStep = new QuestViewChildStep(EMissionItemView.FirstRow, i);
							_003Cpromises_003E5__3.Add(questViewChildStep.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner(), EStepReferenceSource.QuestView));
							questViewStep.ChildSteps.Add(questViewChildStep);
						}
						val3 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__3);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateChildSteps_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_01a4;
					}
					questViewStep.ChildSteps?.ForEach((QuestViewChildStep value) =>
					{
						value.SetActive(visibility: false);
					});
					result = (0, null);
				}
				goto end_IL_000e;
				IL_01a4:
				val.GetResult();
				_003Cpromises_003E5__3.Clear();
				for (int num3 = 0; num3 < _003Cconfig_003E5__2.SubStepInfos.Count; num3++)
				{
					_003Cpromises_003E5__3.Add(questViewStep.ChildSteps[num3].Refresh(_003Cconfig_003E5__2, _003Cconfig_003E5__2.SubStepInfos[num3]));
				}
				val3 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__3);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateChildSteps_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_026a;
				IL_026a:
				val.GetResult();
				int num4 = 0;
				QuestViewChildStep item2 = null;
				for (int num5 = 0; num5 < questViewStep.ChildSteps.Count; num5++)
				{
					QuestViewChildStep questViewChildStep2 = questViewStep.ChildSteps[num5];
					bool flag = num5 < _003Cconfig_003E5__2.SubStepInfos.Count && questViewChildStep2.IsDescribeTextVisible;
					questViewChildStep2.SetActive(flag);
					if (flag)
					{
						num4++;
						item2 = questViewChildStep2;
					}
				}
				result = (num4, item2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003Cpromises_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
			_003Cpromises_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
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

	private readonly List<QuestViewChildStep> ChildSteps = new List<QuestViewChildStep>();

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		ComponentRegisterInfos.Add((3, typeof(UUIItem)));
		ComponentRegisterInfos.Add((4, typeof(UUIItem)));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdate_003Ed__6))]
	public UniTask Update(BehaviorTreeViewShowData? showData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdate_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.showData = showData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdate_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateChildSteps_003Ed__7))]
	private UniTask<(int Count, QuestViewChildStep? LastActiveStep)> UpdateChildSteps()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateChildSteps_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, QuestViewChildStep)>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateChildSteps_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
