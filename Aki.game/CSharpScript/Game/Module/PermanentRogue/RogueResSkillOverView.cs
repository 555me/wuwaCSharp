using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResSkillOverView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDescItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueResSkillOverView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResSkillOverView rogueResSkillOverView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					int num2 = 0;
					List<UniTask> list = new List<UniTask>();
					IDictionary<int, int> skillDict = ActivityPermanentRogueModel.Instance.GetSkillDict(rogueResSkillOverView.SeasonId);
					List<(int, int)> list2 = new List<(int, int)>();
					IEnumerator<int> enumerator = skillDict.Keys.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							int item = current;
							list2.Add((item, skillDict[current]));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					Dictionary<int, RogueResTalentTree> talentConfigMap = new Dictionary<int, RogueResTalentTree>();
					List<(int, int)>.Enumerator enumerator2 = list2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							(int, int) current2 = enumerator2.Current;
							talentConfigMap[current2.Item1] = ConfigRogueResTalentTreeById.GetConfig(current2.Item1, true).Value;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					list2.Sort(((int, int) a, (int, int) b) =>
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Unknown result type (might be due to invalid IL or missing references)
						//IL_0025: Unknown result type (might be due to invalid IL or missing references)
						//IL_002a: Unknown result type (might be due to invalid IL or missing references)
						RogueResTalentTree val4 = talentConfigMap[a.Item1];
						int id = val4.Id;
						val4 = talentConfigMap[b.Item1];
						return id - val4.Id;
					});
					enumerator2 = list2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							(int, int) current3 = enumerator2.Current;
							if (current3.Item2 >= 1)
							{
								UUIItem val = LguiUtil.Instance.CopyItem(rogueResSkillOverView.GetItem(2), (USceneComponent?)(object)rogueResSkillOverView.GetItem(3));
								RogueResSkillDesc rogueResSkillDesc = new RogueResSkillDesc();
								num2 = (rogueResSkillDesc.Index = num2 + 1);
								rogueResSkillDesc.Data = talentConfigMap[current3.Item1];
								rogueResSkillOverView.SkillDescItemList.Add(rogueResSkillDesc);
								list.Add(rogueResSkillDesc.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					LguiUtil.Instance.SetLocalTextNew(rogueResSkillOverView.GetText(0), "Roguelike_SkillNumOverView_Title", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, list2.Count }));
					rogueResSkillOverView.GetItem(2).SetUIActive(false);
					rogueResSkillOverView.GetItem(4).SetUIActive(num2 == 0);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDescItem_003Ed__7>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueResSkillOverView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResSkillOverView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.SeasonId = (int)CS_0024_003C_003E8__locals7.OpenParam;
					CS_0024_003C_003E8__locals7.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals7.GetItem(1));
					CS_0024_003C_003E8__locals7.CaptionItem.SetCloseCallBack(() =>
					{
						UiManager.Instance.CloseView(CS_0024_003C_003E8__locals7.ViewInfo.Name);
					});
					UniTask val = CS_0024_003C_003E8__locals7.InitDescItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	public PopupCaptionItem? CaptionItem;

	public List<RogueResSkillDesc> SkillDescItemList = new List<RogueResSkillDesc>();

	private int SeasonId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SkillDescItemList.Clear();
	}

	[AsyncStateMachine(typeof(_003CInitDescItem_003Ed__7))]
	protected UniTask InitDescItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDescItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDescItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
