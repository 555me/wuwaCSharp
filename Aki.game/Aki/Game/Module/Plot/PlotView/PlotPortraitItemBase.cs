using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Plot.PlotView;

public abstract class PlotPortraitItemBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItemBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItemBase plotPortraitItemBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cb;
					}
					val = plotPortraitItemBase.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__6>(ref val, ref this);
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
				val = plotPortraitItemBase.DestroyAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_00cb;
				IL_00cb:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItemBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Invalid comparison between Unknown and I4
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Invalid comparison between Unknown and I4
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Expected Obj, but got Unknown
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Expected Obj, but got Unknown
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItemBase plotPortraitItemBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0345;
				}
				Speaker val2;
				UniTask task;
				if ((int)plotPortraitItemBase.OwnedSetHeadIcon.Type == 0)
				{
					PlotPortraitItemBase plotPortraitItemBase2 = plotPortraitItemBase;
					IHeadStyle? ownedSetHeadIcon = plotPortraitItemBase.OwnedSetHeadIcon;
					IHeadStyleNormal config = (IHeadStyleNormal)(object)((ownedSetHeadIcon is IHeadStyleNormal) ? ownedSetHeadIcon : null);
					Nullable whoData = ConfigSpeakerById.GetConfig(config.WhoId, true);
					ref Nullable reference = ref whoData;
					object obj;
					if (!reference.HasValue)
					{
						obj = null;
					}
					else
					{
						val2 = reference.GetValueOrDefault();
						obj = val2.HeadIconAsset;
					}
					if (!StringUtils.IsEmpty((string)obj))
					{
						PublicUtil instance = PublicUtil.Instance;
						val2 = whoData.Value;
						plotPortraitItemBase.Name = instance.GetConfigIdByTable(ETableText.SpeakerName, val2.Id);
						UniTaskCompletionSource promise = new UniTaskCompletionSource();
						ResourceSystem instance2 = ResourceSystem.Instance;
						val2 = whoData.Value;
						instance2.LoadAsync<UTexture>(val2.HeadIconAsset, (Action<UTexture, string>)((UTexture? textureData, string _) =>
						{
							//IL_0058: Unknown result type (might be due to invalid IL or missing references)
							//IL_005d: Unknown result type (might be due to invalid IL or missing references)
							if (!ObjectUtils.IsValid((UObject)(object)textureData))
							{
								Log instance7 = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("id", config.WhoId);
								ref(string, object) reference3 = ref buffer[1];
								Speaker value = whoData.Value;
								reference3 = ("path", value.HeadIconAsset);
								instance7.Warn((ELogModule)115, (ELogAuthor)27, "对话人头像资源为空", (ReadOnlySpan<(string, object)>)buffer);
							}
							plotPortraitItemBase2.Texture = textureData;
							promise.TrySetResult();
						}), 100, "js_undefined");
						task = promise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_0194;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "对话人不存在或头像未配置", new ReadOnlySpan<(string, object)>(("id", (object)config.WhoId)));
				}
				else if ((int)plotPortraitItemBase.OwnedSetHeadIcon.Type == 5)
				{
					PlotPortraitItemBase plotPortraitItemBase3 = plotPortraitItemBase;
					IHeadStyle? ownedSetHeadIcon2 = plotPortraitItemBase.OwnedSetHeadIcon;
					IHeadStyleMonsterDisplay config2 = (IHeadStyleMonsterDisplay)(object)((ownedSetHeadIcon2 is IHeadStyleMonsterDisplay) ? ownedSetHeadIcon2 : null);
					Nullable data = ConfigMonsterDisplayById.GetConfig(config2.MonsterDisplayId, true);
					ref Nullable reference2 = ref data;
					object obj2;
					MonsterDisplay val3;
					if (!reference2.HasValue)
					{
						obj2 = null;
					}
					else
					{
						val3 = reference2.GetValueOrDefault();
						obj2 = val3.MonsterPileIconAsset;
					}
					if (!StringUtils.IsEmpty((string)obj2))
					{
						PublicUtil instance3 = PublicUtil.Instance;
						val3 = data.Value;
						plotPortraitItemBase.Intro = instance3.GetConfigIdByTable(ETableText.MonsterDisplayIntroduce, val3.Id);
						PublicUtil instance4 = PublicUtil.Instance;
						val3 = data.Value;
						plotPortraitItemBase.Name = instance4.GetConfigIdByTable(ETableText.MonsterDisplayName, val3.Id);
						UniTaskCompletionSource promise2 = new UniTaskCompletionSource();
						ResourceSystem instance5 = ResourceSystem.Instance;
						val3 = data.Value;
						instance5.LoadAsync<UTexture>(val3.MonsterPileIconAsset, (Action<UTexture, string>)((UTexture? textureData, string _) =>
						{
							//IL_0058: Unknown result type (might be due to invalid IL or missing references)
							//IL_005d: Unknown result type (might be due to invalid IL or missing references)
							if (!ObjectUtils.IsValid((UObject)(object)textureData))
							{
								Log instance7 = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("id", config2.MonsterDisplayId);
								ref(string, object) reference3 = ref buffer[1];
								MonsterDisplay value = data.Value;
								reference3 = ("path", value.MonsterPileIconAsset);
								instance7.Warn((ELogModule)115, (ELogAuthor)19, "怪物半身像资源为空", (ReadOnlySpan<(string, object)>)buffer);
							}
							plotPortraitItemBase3.Texture = textureData;
							promise2.TrySetResult();
						}), 100, "js_undefined");
						task = promise2.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_0345;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "怪物显示不存在或未配置", new ReadOnlySpan<(string, object)>(("id", (object)config2.MonsterDisplayId)));
				}
				else if ((int)plotPortraitItemBase.OwnedSetHeadIcon.Type == 1)
				{
					IHeadStyle? ownedSetHeadIcon3 = plotPortraitItemBase.OwnedSetHeadIcon;
					IHeadStyleVoiceOnly val4 = (IHeadStyleVoiceOnly)(object)((ownedSetHeadIcon3 is IHeadStyleVoiceOnly) ? ownedSetHeadIcon3 : null);
					Nullable config3 = ConfigSpeakerById.GetConfig(val4.WhoId, true);
					if (!config3.HasValue)
					{
						Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "对话人不存在", new ReadOnlySpan<(string, object)>(("id", (object)val4.WhoId)));
					}
					else
					{
						PublicUtil instance6 = PublicUtil.Instance;
						val2 = config3.Value;
						plotPortraitItemBase.Name = instance6.GetConfigIdByTable(ETableText.SpeakerName, val2.Id);
					}
				}
				goto end_IL_000e;
				IL_0194:
				val.GetResult();
				goto end_IL_000e;
				IL_0345:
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
	private struct _003COpenAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItemBase _003C_003E4__this;

		public IHeadStyle param;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItemBase plotPortraitItemBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					plotPortraitItemBase.OwnedSetHeadIcon = param;
					UniTask val = plotPortraitItemBase.CreateAndShowAsync(parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAsync_003Ed__4>(ref val2, ref this);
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

	protected IHeadStyle? OwnedSetHeadIcon;

	protected string? Name;

	protected UTexture? Texture;

	protected string? Intro;

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__4))]
	public UniTask OpenAsync(UUIItem parentItem, IHeadStyle param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract UniTask CreateAndShowAsync(UUIItem parentItem);

	[AsyncStateMachine(typeof(_003CCloseAsync_003Ed__6))]
	public UniTask CloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__7))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		OwnedSetHeadIcon = null;
		Texture = null;
		Name = null;
		Intro = null;
	}
}
