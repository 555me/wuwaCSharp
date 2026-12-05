using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattlePhantomInfo : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattlePhantomInfo _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattlePhantomInfo rogueBattlePhantomInfo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattlePhantomInfo.AffixLayout = new GenericLayout<RogueBattlePhantomInfoAffix, PhantomAffixInfo>((UUILayoutBase)(object)rogueBattlePhantomInfo.GetVerticalLayout(3), rogueBattlePhantomInfo.CreateAffixItem);
					RogueResGainData phantomData = RogueBattleModel.Instance.GetPhantomData();
					List<UniTask> list = new List<UniTask>();
					if (phantomData != null)
					{
						list.Add(rogueBattlePhantomInfo.AffixLayout.RefreshByDataAsync((IReadOnlyList<PhantomAffixInfo>)phantomData.RogueResPhantom.PhantomAffixInfos));
						Nullable rogueResPokemon = RogueBattleConfig.Instance.GetRogueResPokemon(phantomData.RogueResPhantom.ConfigId);
						if (rogueResPokemon.HasValue)
						{
							RogueResPokemon value = rogueResPokemon.Value;
							list.Add(rogueBattlePhantomInfo.SetTextureAsync(value.PokemonIcon, rogueBattlePhantomInfo.GetTexture(1)));
							LguiUtil instance = LguiUtil.Instance;
							UUIText? text = rogueBattlePhantomInfo.GetText(2);
							value = rogueResPokemon.Value;
							instance.SetLocalTextNew(text, value.PokemonName);
						}
					}
					else
					{
						list.Add(rogueBattlePhantomInfo.AffixLayout.RefreshByDataAsync(new List<PhantomAffixInfo>()));
						UUIText? text2 = rogueBattlePhantomInfo.GetText(2);
						if (text2 != null)
						{
							text2.SetText(string.Empty, true);
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	public GenericLayout<RogueBattlePhantomInfoAffix, PhantomAffixInfo>? AffixLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUITexture))
		};
	}

	private RogueBattlePhantomInfoAffix CreateAffixItem()
	{
		return new RogueBattlePhantomInfoAffix();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
