using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolCharacterSpineItem : UiPanelBase
{
	private static class EComponents
	{
		public const int SpineParentItem = 0;

		public const int Spine = 1;

		public const int PnlChat = 2;

		public const int TxtChat = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHideAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolCharacterSpineItem _003C_003E4__this;

		public float fadeDuration;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolCharacterSpineItem solarSchoolCharacterSpineItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolCharacterSpineItem.ShowRequestVersion++;
					UniTask val = solarSchoolCharacterSpineItem.HideInternalAsync(fadeDuration);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideAsync_003Ed__22>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHideInternalAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolCharacterSpineItem _003C_003E4__this;

		public float fadeDuration;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolCharacterSpineItem solarSchoolCharacterSpineItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				solarSchoolCharacterSpineItem.ShowChatBubble(null);
				if (solarSchoolCharacterSpineItem.Character != null)
				{
					UniTask val2 = solarSchoolCharacterSpineItem.Character.HideAsync(fadeDuration);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideInternalAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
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
	private struct _003CShowByRoleSpineAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolCharacterSpineItem _003C_003E4__this;

		public int roleSpineId;

		public bool playVoice;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolCharacterSpineItem solarSchoolCharacterSpineItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
				{
					int version = ++solarSchoolCharacterSpineItem.ShowRequestVersion;
					UniTask val3;
					if (roleSpineId == 0)
					{
						val3 = solarSchoolCharacterSpineItem.HideInternalAsync(0f);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowByRoleSpineAsync_003Ed__20>(ref val2, ref this);
							return;
						}
						goto IL_00a1;
					}
					Nullable roleSpine = SolarSchoolConfig.Instance.GetRoleSpine(roleSpineId);
					if (!roleSpine.HasValue)
					{
						val3 = solarSchoolCharacterSpineItem.HideInternalAsync(0f);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowByRoleSpineAsync_003Ed__20>(ref val2, ref this);
							return;
						}
						goto IL_012a;
					}
					SolarSchoolConfig instance = SolarSchoolConfig.Instance;
					SolarSchoolRoleSpine value = roleSpine.Value;
					Nullable role = instance.GetRole(value.RoleId);
					int num2;
					if (!role.HasValue)
					{
						num2 = 0;
					}
					else
					{
						SolarSchoolRole valueOrDefault = role.GetValueOrDefault();
						num2 = valueOrDefault.SpeakerId;
					}
					int num3 = num2;
					if (num3 == 0)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("roleSpineId", roleSpineId);
						ref(string, object) reference = ref buffer[1];
						value = roleSpine.Value;
						reference = ("roleId", value.RoleId);
						instance2.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 角色表现对应的角色没配 SpeakerId", (ReadOnlySpan<(string, object)>)buffer);
						val3 = solarSchoolCharacterSpineItem.HideInternalAsync(0f);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowByRoleSpineAsync_003Ed__20>(ref val2, ref this);
							return;
						}
						goto IL_024d;
					}
					value = roleSpine.Value;
					int animationId = value.AnimationId;
					value = roleSpine.Value;
					string textKey = value.TextKey;
					value = roleSpine.Value;
					val = solarSchoolCharacterSpineItem.ShowCoreAsync(version, num3, animationId, textKey, value.AudioId, playVoice).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowByRoleSpineAsync_003Ed__20>(ref val, ref this);
						return;
					}
					break;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012a;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024d;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012a:
					val2.GetResult();
					result = false;
					goto end_IL_000e;
					IL_024d:
					val2.GetResult();
					result = false;
					goto end_IL_000e;
					IL_00a1:
					val2.GetResult();
					result = false;
					goto end_IL_000e;
				}
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowCoreAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolCharacterSpineItem _003C_003E4__this;

		public int speakerId;

		public int version;

		public int animationId;

		public string textKey;

		public bool playVoice;

		public string audioId;

		private VisualNovelSpineCharacter _003Ccharacter_003E5__2;

		private VisualNovelAssetCache _003CassetCache_003E5__3;

		private int _003CclearVersion_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolCharacterSpineItem solarSchoolCharacterSpineItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0227;
				}
				_003Ccharacter_003E5__2 = solarSchoolCharacterSpineItem.Character;
				if (_003Ccharacter_003E5__2 != null)
				{
					if (_003Ccharacter_003E5__2.CharacterId != speakerId)
					{
						_003CassetCache_003E5__3 = solarSchoolCharacterSpineItem.EnsureAssetCache();
						_003CclearVersion_003E5__4 = _003CassetCache_003E5__3.ClearVersion;
						val = _003CassetCache_003E5__3.EnsureCharacterAsync(speakerId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowCoreAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_00e6;
					}
					goto IL_0195;
				}
				result = false;
				goto end_IL_000e;
				IL_0195:
				_003Ccharacter_003E5__2.ApplyAnimation(animationId);
				solarSchoolCharacterSpineItem.ShowChatBubble(textKey);
				if (playVoice)
				{
					SolarSchoolUtils.PlayAudio(audioId);
				}
				UniTask val3 = _003Ccharacter_003E5__2.ShowAsync(0f);
				val2 = val3.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCoreAsync_003Ed__21>(ref val2, ref this);
					return;
				}
				goto IL_0227;
				IL_0227:
				val2.GetResult();
				result = solarSchoolCharacterSpineItem.ShowRequestVersion == version;
				goto end_IL_000e;
				IL_00e6:
				if (!val.GetResult())
				{
					if (solarSchoolCharacterSpineItem.ShowRequestVersion != version || _003CassetCache_003E5__3.ClearVersion != _003CclearVersion_003E5__4)
					{
						result = false;
					}
					else
					{
						Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 角色立绘 Spine 资源加载失败", new ReadOnlySpan<(string, object)>(("speakerId", (object)speakerId)));
						result = false;
					}
				}
				else if (solarSchoolCharacterSpineItem.ShowRequestVersion != version)
				{
					result = false;
				}
				else
				{
					if (_003Ccharacter_003E5__2.Load(speakerId) && solarSchoolCharacterSpineItem.ShowRequestVersion == version)
					{
						_003CassetCache_003E5__3 = null;
						goto IL_0195;
					}
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccharacter_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccharacter_003E5__2 = null;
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

	public const string ResourceId = "PnlSpineParentItem";

	private LevelSequencePlayer? SequencePlayer;

	private bool ShouldApplyPortraitTransform;

	private bool ShouldPinRootToOrigin;

	private bool ShouldShowChatBubble = true;

	private VisualNovelAssetCache? AssetCache;

	private bool OwnsAssetCache;

	private int ShowRequestVersion;

	private string? CurrentChatTextKey;

	public VisualNovelSpineCharacter? Character { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		USpineSkeletonAnimationComponent spine = GetSpine(1);
		UUIItem rootItem = GetRootItem();
		UUIItem item = GetItem(0);
		SequencePlayer = new LevelSequencePlayer(rootItem);
		Character = new VisualNovelSpineCharacter(rootItem, item, spine, SequencePlayer, () => AssetCache, ShouldApplyPortraitTransform, ShouldPinRootToOrigin);
		ShowChatBubble(null);
		return UniTask.CompletedTask;
	}

	public void EnablePortraitTransform()
	{
		ShouldApplyPortraitTransform = true;
	}

	public void EnableRootPinnedToOrigin()
	{
		ShouldPinRootToOrigin = true;
	}

	public void SetChatBubbleEnabled(bool enabled)
	{
		if (ShouldShowChatBubble != enabled)
		{
			ShouldShowChatBubble = enabled;
			ApplyChatBubble();
		}
	}

	public void SetAssetCache(VisualNovelAssetCache assetCache)
	{
		if (OwnsAssetCache)
		{
			AssetCache?.Clear();
			OwnsAssetCache = false;
		}
		AssetCache = assetCache;
	}

	[AsyncStateMachine(typeof(_003CShowByRoleSpineAsync_003Ed__20))]
	public UniTask<bool> ShowByRoleSpineAsync(int roleSpineId, bool playVoice = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowByRoleSpineAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.roleSpineId = roleSpineId;
		obj.playVoice = playVoice;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowByRoleSpineAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowCoreAsync_003Ed__21))]
	private UniTask<bool> ShowCoreAsync(int version, int speakerId, int animationId, string? textKey, string? audioId, bool playVoice)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCoreAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.version = version;
		obj.speakerId = speakerId;
		obj.animationId = animationId;
		obj.textKey = textKey;
		obj.audioId = audioId;
		obj.playVoice = playVoice;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCoreAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideAsync_003Ed__22))]
	public UniTask HideAsync(float fadeDuration = 0f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fadeDuration = fadeDuration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideInternalAsync_003Ed__23))]
	private UniTask HideInternalAsync(float fadeDuration)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideInternalAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fadeDuration = fadeDuration;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideInternalAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowChatBubble(string? textKey)
	{
		CurrentChatTextKey = textKey;
		ApplyChatBubble();
	}

	private void ApplyChatBubble()
	{
		UUIItem? item = GetItem(2);
		string text = (ShouldShowChatBubble ? SolarSchoolUtils.GetTextWithPlaceholder(CurrentChatTextKey) : string.Empty);
		item.SetUIActive(!string.IsNullOrEmpty(text));
		GetText(3).SetText(text, true);
	}

	private VisualNovelAssetCache EnsureAssetCache()
	{
		if (AssetCache == null)
		{
			AssetCache = new VisualNovelAssetCache(new SolarSchoolVisualNovelConfigCenter());
			OwnsAssetCache = true;
		}
		return AssetCache;
	}

	protected override void OnBeforeDestroy()
	{
		Character?.Destroy();
		Character = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		if (OwnsAssetCache)
		{
			AssetCache?.Clear();
			OwnsAssetCache = false;
		}
		AssetCache = null;
		ShowRequestVersion = 0;
		CurrentChatTextKey = null;
	}
}
