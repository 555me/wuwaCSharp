using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.MechaSync;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Sequence.Common_Seq.Video.SplitScreen;
using AkiClient.Game.Aki.Sequence.Common_Seq.Video.SplitScreen.SplitScreenData;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DreamLink;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;

namespace CSharpScript.Game.Module.Battle;

[Model(0)]
public class BattleLinkModel : ModelBase
{
	private enum ELinkTriggerStep
	{
		Start,
		Role1End,
		Role2End,
		Role3End
	}

	public class LinkRoleData
	{
		public int RoleId;

		public UClass? SeqBpClass;

		public UAnimSequence? Anim;

		public USkeletalMesh? Mesh;

		public UAnimMontage? Montage;

		public BP_SplitScreenCharacterData_C? DataAsset;

		public Dictionary<string, UAnimSequence>? WeaponAnimMap;

		public Dictionary<string, USkeletalMesh>? WeaponMeshMap;
	}

	public class LinkRoleMorphData
	{
		public int RoleId;

		public LinkRoleData? LinkRoleData;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass65_0<T> where T : notnull, UObject, IUnrealUObject
	{
		public bool callbackCompleted;

		public int handle;

		public UniTaskCompletionSource completion;

		public CancellationToken token;

		public string path;

		public Action<T> onLoaded;

		internal void _003CLoadLinkAsset_003Eb__1(T? asset, string _)
		{
			callbackCompleted = true;
			if (token.IsCancellationRequested)
			{
				completion.TrySetCanceled(token);
				return;
			}
			try
			{
				object obj = asset;
				if (obj == null || !((UnrealObject)obj).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]预加载资源失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
					completion.TrySetResult();
				}
				else
				{
					onLoaded(asset);
					completion.TrySetResult();
				}
			}
			catch (Exception ex)
			{
				completion.TrySetException(ex);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCharacterRes_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EBattlleLinkType type;

		public BattleLinkModel _003C_003E4__this;

		public List<int> roleIdList;

		public CancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					bool flag = type == EBattlleLinkType.AnimNotify || !battleLinkModel.CheckInDreamLink();
					List<int>.Enumerator enumerator = roleIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (flag)
							{
								if (battleLinkModel.ModelIdMap != null && battleLinkModel.ModelIdMap.TryGetValue(current, out var value))
								{
									battleLinkModel.PushLoadCharacterResPromise(list, type, token, current, value, isNewLink: true);
								}
								if (battleLinkModel.MorphModelIdMap != null && battleLinkModel.MorphModelIdMap.TryGetValue(current, out var value2))
								{
									battleLinkModel.PushLoadCharacterResPromise(list, type, token, current, value2, isNewLink: true);
								}
							}
							else
							{
								battleLinkModel.PushLoadCharacterResPromise(list, type, token, current);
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
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCharacterRes_003Ed__75>(ref val2, ref this);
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
	private struct _003CLoadDataAsset_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> roleIdList;

		public BattleLinkModel _003C_003E4__this;

		public EBattlleLinkType type;

		public CancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<int>.Enumerator enumerator = roleIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							battleLinkModel.GetRoleConfig(current, type, out var linkConfig, out var battleLinkCharacter);
							LinkCharacter value;
							if (linkConfig.HasValue)
							{
								value = linkConfig.Value;
								int id = value.Id;
								value = linkConfig.Value;
								string path = battleLinkModel.ResolveCharacterDataAssetPath(id, value.CharacterDataAsset);
								value = linkConfig.Value;
								list.Add(battleLinkModel.LoadCharacterDataAsset(current, value.Id, path, token));
							}
							else if (battleLinkCharacter.HasValue)
							{
								BattleLinkCharacter value2 = battleLinkCharacter.Value;
								int id2 = value2.Id;
								value2 = battleLinkCharacter.Value;
								list.Add(battleLinkModel.LoadCharacterDataAsset(current, id2, value2.CharacterDataAsset, token));
							}
							else
							{
								Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][LoadDataAsset]找不到roleId的配置", new ReadOnlySpan<(string, object)>(("roleid", (object)current)));
							}
							Dictionary<int, int>? morphModelIdMap = battleLinkModel.MorphModelIdMap;
							if (morphModelIdMap != null && morphModelIdMap.ContainsKey(current))
							{
								Nullable morphRoleConfig = battleLinkModel.GetMorphRoleConfig(current);
								if (morphRoleConfig.HasValue)
								{
									value = morphRoleConfig.Value;
									int id3 = value.Id;
									value = morphRoleConfig.Value;
									string path2 = battleLinkModel.ResolveCharacterDataAssetPath(id3, value.CharacterDataAsset);
									value = morphRoleConfig.Value;
									list.Add(battleLinkModel.LoadCharacterDataAsset(current, value.Id, path2, token));
								}
								else
								{
									Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][LoadDataAsset]找不到roleId的变身配置", new ReadOnlySpan<(string, object)>(("roleid", (object)current)));
								}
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
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDataAsset_003Ed__74>(ref val2, ref this);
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
	private struct _003CLoadLinkAsset_003Ed__65<T> : IAsyncStateMachine where T : notnull, UObject, IUnrealUObject
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public string path;

		public Action<T> onLoaded;

		private _003C_003Ec__DisplayClass65_0<T> _003C_003E8__1;

		private CancellationTokenRegistration _003Cregistration_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Expected Obj, but got Unknown
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_00de;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass65_0<T>();
				_003C_003E8__1.token = token;
				_003C_003E8__1.path = path;
				_003C_003E8__1.onLoaded = onLoaded;
				_003C_003E8__1.token.ThrowIfCancellationRequested();
				if (!string.IsNullOrEmpty(_003C_003E8__1.path))
				{
					_003C_003E8__1.completion = new UniTaskCompletionSource();
					_003C_003E8__1.handle = -1;
					_003C_003E8__1.callbackCompleted = false;
					_003Cregistration_003E5__2 = _003C_003E8__1.token.Register(CancelLoad);
					goto IL_00de;
				}
				Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]预加载资源路径为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_00de:
				try
				{
					Awaiter val;
					if (num != 0)
					{
						_003C_003E8__1.handle = ResourceSystem.Instance.LoadAsync<T>(_003C_003E8__1.path, (Action<T, string>)((T? asset, string _) =>
						{
							_003C_003E8__1.callbackCompleted = true;
							if (_003C_003E8__1.token.IsCancellationRequested)
							{
								_003C_003E8__1.completion.TrySetCanceled(_003C_003E8__1.token);
								return;
							}
							try
							{
								object obj2 = asset;
								if (obj2 == null || !((UnrealObject)obj2).IsValid())
								{
									Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]预加载资源失败", new ReadOnlySpan<(string, object)>(("path", (object)_003C_003E8__1.path)));
									_003C_003E8__1.completion.TrySetResult();
								}
								else
								{
									_003C_003E8__1.onLoaded(asset);
									_003C_003E8__1.completion.TrySetResult();
								}
							}
							catch (Exception ex)
							{
								_003C_003E8__1.completion.TrySetException(ex);
							}
						}), 100, "js_undefined");
						if (_003C_003E8__1.token.IsCancellationRequested)
						{
							CancelLoad();
						}
						UniTask task = _003C_003E8__1.completion.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLinkAsset_003Ed__65<T>>(ref val, ref this);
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
				}
				catch
				{
					if (!_003C_003E8__1.callbackCompleted && _003C_003E8__1.handle != -1)
					{
						int num2 = _003C_003E8__1.handle;
						_003C_003E8__1.handle = -1;
						ResourceSystem.Instance.CancelAsyncLoad(num2);
					}
					throw;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003Cregistration_003E5__2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cregistration_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cregistration_003E5__2 = default;
			_003C_003Et__builder.SetResult();
			void CancelLoad()
			{
				try
				{
					if (!((_003C_003Ec__DisplayClass65_0<T>)(object)this).callbackCompleted && ((_003C_003Ec__DisplayClass65_0<T>)(object)this).handle != -1)
					{
						int num3 = ((_003C_003Ec__DisplayClass65_0<T>)(object)this).handle;
						((_003C_003Ec__DisplayClass65_0<T>)(object)this).handle = -1;
						ResourceSystem.Instance.CancelAsyncLoad(num3);
					}
				}
				finally
				{
					((_003C_003Ec__DisplayClass65_0<T>)(object)this).completion.TrySetCanceled(((_003C_003Ec__DisplayClass65_0<T>)(object)this).token);
				}
			}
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
	private struct _003CLoadSplitScreenRes_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EBattlleLinkType type;

		public BattleLinkModel _003C_003E4__this;

		public CancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>(3);
					HashSet<string> hashSet;
					HashSet<string>.Enumerator enumerator;
					switch (type)
					{
					case EBattlleLinkType.Normal:
					{
						list.Add(battleLinkModel.LoadMainBp(type, token));
						bool flag = battleLinkModel.CheckInDreamLink();
						list.Add(battleLinkModel.LoadSeq(flag ? "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC3_Connect_Skill.SC3_Connect_Skill" : "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New", token));
						list.Add(battleLinkModel.LoadSeq(flag ? "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC2_Connect_Skill.SC2_Connect_Skill" : "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New", token));
						break;
					}
					case EBattlleLinkType.AnimNotify:
					{
						list.Add(battleLinkModel.LoadMainBp(type, token));
						hashSet = new HashSet<string> { "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New", "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New" };
						Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(battleLinkModel.PreloadConfigId);
						if (linkPreloadConfig.HasValue)
						{
							LinkPreload valueOrDefault = linkPreloadConfig.GetValueOrDefault();
							if (valueOrDefault.LinkPreloadType == 1)
							{
								for (int i = 0; i < valueOrDefault.ExtraSequencePathsLength; i++)
								{
									string text = valueOrDefault.ExtraSequencePaths(i);
									if (string.IsNullOrWhiteSpace(text) || text == "None")
									{
										Log instance2 = Log.Instance;
										_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
										buffer2[0] = ("configId", battleLinkModel.PreloadConfigId);
										buffer2[1] = ("index", i);
										buffer2[2] = ("path", text);
										instance2.Error((ELogModule)35, (ELogAuthor)18, "[BattleLink][LoadSplitScreenRes]AN额外Sequence路径无效，跳过该项加载", (ReadOnlySpan<(string, object)>)buffer2);
									}
									else
									{
										hashSet.Add(text);
									}
								}
								goto IL_025b;
							}
						}
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("configId", battleLinkModel.PreloadConfigId);
						ref(string, object) reference = ref buffer3[1];
						int? num2;
						if (!linkPreloadConfig.HasValue)
						{
							num2 = null;
						}
						else
						{
							LinkPreload valueOrDefault2 = linkPreloadConfig.GetValueOrDefault();
							num2 = valueOrDefault2.LinkPreloadType;
						}
						reference = ("preloadType", num2);
						instance3.Error((ELogModule)35, (ELogAuthor)18, "[BattleLink][LoadSplitScreenRes]帧事件 Link 预加载配置不存在或类型不匹配", (ReadOnlySpan<(string, object)>)buffer3);
						goto IL_025b;
					}
					default:
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("configId", battleLinkModel.PreloadConfigId);
							buffer[1] = ("type", type);
							instance.Error((ELogModule)35, (ELogAuthor)18, "[BattleLink][LoadSplitScreenRes]无效预加载类型", (ReadOnlySpan<(string, object)>)buffer);
							break;
						}
						IL_025b:
						enumerator = hashSet.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								list.Add(battleLinkModel.LoadSeq(current, token));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						break;
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSplitScreenRes_003Ed__72>(ref val2, ref this);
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
	private struct _003CRunLinkPreload_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationTokenSource cancellation;

		public EBattlleLinkType type;

		public BattleLinkModel _003C_003E4__this;

		public int configId;

		public bool preloadTeam;

		public bool canReuse;

		public CustomPromise<bool> completion;

		private CancellationToken _003Ctoken_003E5__2;

		private bool _003Csuccess_003E5__3;

		private List<int> _003CroleIds_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0386: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					_003Ctoken_003E5__2 = cancellation.Token;
					_003Csuccess_003E5__3 = false;
				}
				try
				{
					bool flag;
					Awaiter val;
					Nullable linkPreloadConfig;
					UniTask val2;
					switch (num)
					{
					default:
						flag = false;
						switch (type)
						{
						case EBattlleLinkType.Normal:
							goto IL_0059;
						case EBattlleLinkType.AnimNotify:
							goto IL_0186;
						}
						goto end_IL_002b;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0323;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03a2;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0421;
						}
						IL_0186:
						linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(configId);
						if (linkPreloadConfig.HasValue)
						{
							battleLinkModel.PreloadConfigId = configId;
							if (battleLinkModel.PrepareAnPreloadRoles(linkPreloadConfig.Value, out _003CroleIds_003E5__4))
							{
								goto IL_01cc;
							}
						}
						goto end_IL_002b;
						IL_0323:
						val.GetResult();
						_003Ctoken_003E5__2.ThrowIfCancellationRequested();
						val2 = battleLinkModel.LoadDataAsset(_003CroleIds_003E5__4, type, _003Ctoken_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLinkPreload_003Ed__63>(ref val, ref this);
							return;
						}
						goto IL_03a2;
						IL_0059:
						battleLinkModel.ResetAnResourcesForNormal();
						if (configId != 0)
						{
							battleLinkModel.SetPreloadConfigId(configId);
						}
						else
						{
							battleLinkModel.PreloadConfigId = 0;
						}
						if (preloadTeam)
						{
							List<int> teamRoleConfigIdList = SceneTeamModel.Instance.GetTeamRoleConfigIdList(onlyMyRole: false, getBaseRoleId: true);
							if (battleLinkModel.CheckInMechaSyncLink())
							{
								if (!teamRoleConfigIdList.Contains(7101))
								{
									teamRoleConfigIdList.Add(7101);
								}
							}
							else
							{
								teamRoleConfigIdList.Remove(7101);
							}
							battleLinkModel.SetRoleIdList(teamRoleConfigIdList);
							battleLinkModel.ClearRoleRes(teamRoleConfigIdList);
						}
						else if (battleLinkModel.CheckInNewBattleLink() && (battleLinkModel.RoleIdList == null || battleLinkModel.ModelIdMap == null || battleLinkModel.ModelIdMap.Count == 0))
						{
							battleLinkModel.SetRoleIdList(SceneTeamModel.Instance.GetTeamRoleConfigIdList(onlyMyRole: false, getBaseRoleId: true));
						}
						flag = canReuse && battleLinkModel.PreloadRoleIds != null && battleLinkModel.RoleIdList != null && battleLinkModel.PreloadRoleIds.Count >= battleLinkModel.RoleIdList.Count && NoLinq.All<int>((IEnumerable<int>)battleLinkModel.RoleIdList, (Func<int, bool>)battleLinkModel.PreloadRoleIds.Contains);
						_003CroleIds_003E5__4 = (flag ? new List<int>(battleLinkModel.PreloadRoleIds) : (battleLinkModel.GetPreloadRoleIds() ?? new List<int>()));
						goto IL_01cc;
						IL_01cc:
						if (type != EBattlleLinkType.AnimNotify)
						{
							goto IL_025d;
						}
						if (_003CroleIds_003E5__4.Count != 0)
						{
							_003CroleIds_003E5__4 = new List<int>(NoLinq.Distinct<int>((IEnumerable<int>)_003CroleIds_003E5__4));
							flag = canReuse && battleLinkModel.CheckPreloadedRoles(_003CroleIds_003E5__4, type) && battleLinkModel.CheckPreloadedSequences(type);
							goto IL_025d;
						}
						Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][RunLinkPreload]预加载角色列表为空", new ReadOnlySpan<(string, object)>(("configId", (object)configId)));
						goto end_IL_002b;
						IL_0421:
						val.GetResult();
						_003Ctoken_003E5__2.ThrowIfCancellationRequested();
						if (type != EBattlleLinkType.AnimNotify || (battleLinkModel.CheckPreloadedRoles(_003CroleIds_003E5__4, type) && battleLinkModel.CheckPreloadedSequences(type)))
						{
							battleLinkModel.InitMainBp();
							if (type == EBattlleLinkType.Normal)
							{
								List<int>? roleIdList = battleLinkModel.RoleIdList;
								if (roleIdList != null && roleIdList.Count > 0)
								{
									battleLinkModel.ResetMainBp();
								}
							}
							break;
						}
						Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][RunLinkPreload]预加载资源不完整", new ReadOnlySpan<(string, object)>(("configId", (object)configId)));
						goto end_IL_002b;
						IL_03a2:
						val.GetResult();
						_003Ctoken_003E5__2.ThrowIfCancellationRequested();
						val2 = battleLinkModel.LoadCharacterRes(_003CroleIds_003E5__4, type, _003Ctoken_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLinkPreload_003Ed__63>(ref val, ref this);
							return;
						}
						goto IL_0421;
						IL_025d:
						if (flag)
						{
							break;
						}
						if (type == EBattlleLinkType.AnimNotify)
						{
							battleLinkModel.ClearRoleRes(_003CroleIds_003E5__4);
						}
						battleLinkModel.PreloadRoleIds = null;
						if (type == EBattlleLinkType.AnimNotify || !canReuse)
						{
							battleLinkModel.PreloadedSequences.Clear();
							battleLinkModel.ThreeRoleSeq = null;
							battleLinkModel.TwoRoleSeq = null;
						}
						battleLinkModel.PrepareRoleResourceCache(_003CroleIds_003E5__4, type);
						val2 = battleLinkModel.LoadSplitScreenRes(type, _003Ctoken_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunLinkPreload_003Ed__63>(ref val, ref this);
							return;
						}
						goto IL_0323;
					}
					_003Ctoken_003E5__2.ThrowIfCancellationRequested();
					if (battleLinkModel.PreloadCancellation == cancellation)
					{
						battleLinkModel.PreloadRoleIds = _003CroleIds_003E5__4;
						battleLinkModel.PreloadConfigId = configId;
						battleLinkModel.PreloadedLinkType = type;
						_003Csuccess_003E5__3 = true;
						_003CroleIds_003E5__4 = null;
					}
					end_IL_002b:;
				}
				catch (OperationCanceledException) when (_003Ctoken_003E5__2.IsCancellationRequested)
				{
				}
				catch (Exception ex2)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("configId", configId);
					buffer[1] = ("error", ex2.ToString());
					instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][RunLinkPreload]预加载异常", (ReadOnlySpan<(string, object)>)buffer);
				}
				finally
				{
					if (num < 0)
					{
						try
						{
							cancellation.Cancel();
						}
						finally
						{
							if (num < 0)
							{
								bool flag2 = false;
								if (battleLinkModel.PreloadCancellation == cancellation)
								{
									if (!_003Csuccess_003E5__3)
									{
										battleLinkModel.PreloadedLinkType = EBattlleLinkType.Max;
										battleLinkModel.PreloadRoleIds = null;
									}
									battleLinkModel.PreloadCancellation = null;
									flag2 = _003Csuccess_003E5__3;
								}
								cancellation.Dispose();
								if (flag2 && battleLinkModel.CheckPreloadComplete(configId, type))
								{
									BattleLinkController.Instance.NotifyResourceComplete(configId);
								}
								completion.SetResult(flag2);
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctoken_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctoken_003E5__2 = default;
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

	private const int THREE_ROLE = 3;

	private const int TWO_ROLE = 2;

	private const int ACTIVITY_ID = 102600001;

	private const int LINK_COMMON_PARAM_ROW = 1;

	private const string DEFAULT_COMP_NAME = "WeaponCase";

	private OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> MainBp;

	private ULevelSequence? ThreeRoleSeq;

	private ULevelSequence? TwoRoleSeq;

	private Dictionary<int, LinkRoleData>? LinkRoleDataMap;

	private Dictionary<int, LinkRoleMorphData>? LinkRoleMorphDataMap;

	private int InstanceId = -1;

	private int PlayerRoleId = -1;

	private List<int>? RoleIdList;

	private bool IsThreeRoleTeam;

	private bool IsTwoRoleTeam;

	private int OneRoleTeammateRoleId;

	private List<int>? LinkEntityIds;

	private int? LinkDuration;

	private bool IsLinkSkillInCd;

	private Dictionary<int, List<int>>? PreloadRoleIdsMap;

	private List<int>? PreloadRoleIds;

	private Dictionary<int, int>? ModelIdMap;

	private Dictionary<int, int>? MorphModelIdMap;

	private int PreloadConfigId;

	private CancellationTokenSource? PreloadCancellation;

	private bool IsUnloadingLinkResources;

	private readonly Dictionary<string, ULevelSequence> PreloadedSequences = new Dictionary<string, ULevelSequence>();

	public bool NewLinkGmTest;

	private ULevelSequence? AnSeq;

	private ELinkStatus LinkStatus;

	private ENewLinkStatus NewLinkStatus;

	private int NewLinkId;

	private static BattleLinkModel? _Instance;

	public EBattlleLinkType BattleLinkType { get; private set; }

	public EBattlleLinkType PreloadedLinkType { get; private set; } = EBattlleLinkType.Max;

	public bool IsLinkPreloading
	{
		get
		{
			if (PreloadCancellation == null)
			{
				return IsUnloadingLinkResources;
			}
			return true;
		}
	}

	public static BattleLinkModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		try
		{
			BattleLinkController.Instance.UnloadResources("BattleLinkModel.OnLeaveLevel");
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][OnLeaveLevel]离场收尾异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
		}
		ResetLevelState();
		return true;
	}

	private void ClearPreloadedResourceReferences()
	{
		PreloadedSequences.Clear();
		if (MainBp.HasValue)
		{
			if (MainBp.IsT1)
			{
				ActorSystem.Instance.Put("BattleLinkModel.OnLeaveLevel", (AActor)(object)MainBp.AsT1, (TClearFunction)null);
			}
			else if (MainBp.IsT2)
			{
				ActorSystem.Instance.Put("BattleLinkModel.OnLeaveLevel", (AActor)(object)MainBp.AsT2, (TClearFunction)null);
			}
		}
		MainBp.Clear();
		ThreeRoleSeq = null;
		TwoRoleSeq = null;
		LinkRoleDataMap?.Clear();
		LinkRoleMorphDataMap?.Clear();
		ModelIdMap?.Clear();
		MorphModelIdMap?.Clear();
		RoleIdList = null;
		InstanceId = -1;
		PlayerRoleId = -1;
		IsThreeRoleTeam = false;
		IsTwoRoleTeam = false;
		PreloadRoleIds = null;
		PreloadConfigId = 0;
		AnSeq = null;
	}

	private void ResetLevelState()
	{
		IsLinkSkillInCd = false;
		LinkEntityIds = null;
		LinkStatus = ELinkStatus.None;
		NewLinkStatus = ENewLinkStatus.None;
		NewLinkId = 0;
		NewLinkGmTest = false;
		ResetBattleLinkType();
	}

	protected override bool OnClear()
	{
		return ((ModelBase)this).OnLeaveLevel();
	}

	private void ClearRoleRes(List<int> roleIdList)
	{
		PreloadedLinkType = EBattlleLinkType.Max;
		if (PreloadRoleIds != null)
		{
			List<int> list = new List<int>();
			foreach (int preloadRoleId in PreloadRoleIds)
			{
				if (!roleIdList.Contains(preloadRoleId))
				{
					list.Add(preloadRoleId);
					LinkRoleDataMap?.Remove(preloadRoleId);
					LinkRoleMorphDataMap?.Remove(preloadRoleId);
				}
			}
			{
				foreach (int item in list)
				{
					PreloadRoleIds.Remove(item);
				}
				return;
			}
		}
		LinkRoleDataMap?.Clear();
		LinkRoleMorphDataMap?.Clear();
	}

	private List<int>? GetPreloadRoleIds()
	{
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInNewBattleLink())
		{
			return RoleIdList;
		}
		if (CheckInSpecialBattleLink())
		{
			if (PreloadConfigId != 0)
			{
				Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(PreloadConfigId);
				if (linkPreloadConfig.HasValue)
				{
					LinkPreload value = linkPreloadConfig.Value;
					int roleIdListLength = value.RoleIdListLength;
					List<int> list = new List<int>(roleIdListLength);
					for (int i = 0; i < roleIdListLength; i++)
					{
						list.Add(value.RoleIdList(i));
					}
					Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
					object obj;
					if (!linkParam.HasValue)
					{
						obj = null;
					}
					else
					{
						LinkParam valueOrDefault = linkParam.GetValueOrDefault();
						obj = valueOrDefault.ChangeGenderMap();
					}
					Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
					for (int j = 0; j < list.Count; j++)
					{
						int num = list[j];
						int num2 = num;
						if (dictionary != null && dictionary.ContainsKey(num))
						{
							Nullable mainRoleById = RoleConfig.Instance.GetMainRoleById(num);
							if (mainRoleById.HasValue)
							{
								MainRoleConfig value2 = mainRoleById.Value;
								if (value2.Gender != (int)PlayerInfoModel.Instance.GetPlayerGender())
								{
									num2 = dictionary.GetValueOrDefault(num, num);
									list[list.IndexOf(num)] = num2;
								}
							}
						}
						Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num2);
						int? num3;
						if (!roleConfig.HasValue)
						{
							num3 = null;
						}
						else
						{
							RoleInfo valueOrDefault2 = roleConfig.GetValueOrDefault();
							num3 = valueOrDefault2.MeshId;
						}
						int? num4 = num3;
						if (!num4.HasValue || num4 == 0)
						{
							Nullable roleConfig2 = BattleLinkConfig.Instance.GetRoleConfig(num2);
							if (roleConfig2.HasValue)
							{
								LinkCharacter valueOrDefault3 = roleConfig2.GetValueOrDefault();
								if (valueOrDefault3.RoleId == num2)
								{
									num4 = num2;
								}
							}
						}
						if (num4.HasValue && num4 != 0)
						{
							if (ModelIdMap == null)
							{
								ModelIdMap = new Dictionary<int, int>();
							}
							ModelIdMap[num2] = num4.Value;
						}
					}
					return list;
				}
			}
			return null;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (PreloadRoleIdsMap == null)
		{
			Nullable activityConfig = DreamLinkConfig.Instance.GetActivityConfig(102600001);
			if (!activityConfig.HasValue)
			{
				return null;
			}
			RogueWhiteCat value3 = activityConfig.Value;
			Dictionary<int, string> dictionary2 = value3.PreloadRoleIds();
			PreloadRoleIdsMap = new Dictionary<int, List<int>>();
			foreach (KeyValuePair<int, string> item in dictionary2)
			{
				string[] array = item.Value.Split(';');
				List<int> list2 = new List<int>(array.Length);
				for (int k = 0; k < array.Length; k++)
				{
					list2.Add(int.Parse(array[k]));
				}
				PreloadRoleIdsMap[item.Key] = list2;
			}
		}
		if (!PreloadRoleIdsMap.TryGetValue(instanceId, out List<int> value4))
		{
			return RoleIdList;
		}
		return value4;
	}

	public void SetRoleIdList(List<int> roleIdList)
	{
		RoleIdList = new List<int>(roleIdList);
		bool flag = true;
		switch (BattleLinkType)
		{
		default:
			return;
		case EBattlleLinkType.Normal:
			flag = PrepareNormalRoleModels(roleIdList);
			break;
		case EBattlleLinkType.AnimNotify:
			flag = false;
			break;
		}
		IsThreeRoleTeam = false;
		IsTwoRoleTeam = false;
		if (roleIdList.Count == 3)
		{
			IsThreeRoleTeam = true;
		}
		else if (roleIdList.Count == 2)
		{
			IsTwoRoleTeam = true;
		}
		if (IsThreeRoleTeam || IsTwoRoleTeam)
		{
			if (CheckInAnLink())
			{
				PlayerRoleId = roleIdList[0];
				return;
			}
			int num = roleIdList[0];
			if (flag)
			{
				SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
				if (getCurrentTeamItem != null)
				{
					num = RoleConfig.Instance.GetBaseRoleId(getCurrentTeamItem.GetConfigId);
				}
			}
			List<int> list = new List<int>(roleIdList);
			list.Remove(num);
			list.Insert(1, num);
			RoleIdList = list;
			PlayerRoleId = num;
		}
		else
		{
			PlayerRoleId = -1;
		}
	}

	private bool PrepareNormalRoleModels(List<int> roleIdList)
	{
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		ResetAnResourcesForNormal();
		bool result = true;
		if (CheckInNewBattleLink())
		{
			List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
			ModelIdMap?.Clear();
			MorphModelIdMap?.Clear();
			OneRoleTeammateRoleId = 0;
			Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
			foreach (SceneTeamItem item in teamItems)
			{
				int baseRoleId = RoleConfig.Instance.GetBaseRoleId(item.GetConfigId);
				if (!roleIdList.Contains(baseRoleId) || baseRoleId == 7101)
				{
					continue;
				}
				WorldEntity? worldEntity = (CreatureModel.Instance?.GetEntity(item.GetCreatureDataId()))?.Entity;
				int valueOrDefault = ((worldEntity == null) ? ((int?)null) : ((Entity)worldEntity).GetComponent<CreatureDataComponent>()?.GetModelId()).GetValueOrDefault();
				if (valueOrDefault != 0)
				{
					if (ModelIdMap == null)
					{
						ModelIdMap = new Dictionary<int, int>();
					}
					ModelIdMap[baseRoleId] = valueOrDefault;
				}
				if (!linkParam.HasValue)
				{
					continue;
				}
				LinkParam valueOrDefault2 = linkParam.GetValueOrDefault();
				if (valueOrDefault2.MorphModelIdMap().TryGetValue(valueOrDefault, out var value))
				{
					if (MorphModelIdMap == null)
					{
						MorphModelIdMap = new Dictionary<int, int>();
					}
					MorphModelIdMap[baseRoleId] = value;
				}
			}
			if (CheckInMechaSyncLink())
			{
				Dictionary<int, int>? modelIdMap = ModelIdMap;
				if (modelIdMap == null || !modelIdMap.ContainsKey(7101))
				{
					if (ModelIdMap == null)
					{
						ModelIdMap = new Dictionary<int, int>();
					}
					ModelIdMap[7101] = 710100101;
				}
			}
			else
			{
				ModelIdMap?.Remove(7101);
			}
			if (teamItems.Count == 1 && !CheckInMechaSyncLink())
			{
				int linkIdByRoleIdList = RogueBattleModel.Instance.GetLinkIdByRoleIdList(roleIdList);
				Nullable linkDataConfig = BattleLinkConfig.Instance.GetLinkDataConfig(linkIdByRoleIdList);
				if (linkDataConfig.HasValue)
				{
					LinkData value2 = linkDataConfig.Value;
					if (value2.IsEnableOneRoleBurst != 0)
					{
						value2 = linkDataConfig.Value;
						int oneRoleBurstTeammateId = value2.OneRoleBurstTeammateId;
						Nullable roleConfig = BattleLinkConfig.Instance.GetRoleConfig(oneRoleBurstTeammateId);
						if (roleConfig.HasValue)
						{
							LinkCharacter value3 = roleConfig.Value;
							int roleId = value3.RoleId;
							if (ModelIdMap != null)
							{
								ModelIdMap[roleId] = oneRoleBurstTeammateId;
							}
							roleIdList.Add(roleId);
							OneRoleTeammateRoleId = roleId;
						}
					}
				}
			}
		}
		else if (CheckInSpecialBattleLink())
		{
			result = false;
		}
		return result;
	}

	public CustomPromise<bool> PreloadRes()
	{
		return StartLinkPreload(EBattlleLinkType.Normal, GetNormalPreloadConfigId(), preloadTeam: false);
	}

	public CustomPromise<bool> PreloadRes(int configId, EBattlleLinkType type)
	{
		return StartLinkPreload(type, configId, preloadTeam: false);
	}

	public CustomPromise<bool> PreloadTeamRoleRes()
	{
		return StartLinkPreload(EBattlleLinkType.Normal, GetNormalPreloadConfigId(), preloadTeam: true);
	}

	private int GetNormalPreloadConfigId()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (PreloadConfigId != 0)
		{
			Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(PreloadConfigId);
			if (linkPreloadConfig.HasValue)
			{
				LinkPreload valueOrDefault = linkPreloadConfig.GetValueOrDefault();
				if (valueOrDefault.LinkPreloadType == 0)
				{
					return PreloadConfigId;
				}
			}
		}
		return 0;
	}

	public bool CheckPreloadComplete(int configId, EBattlleLinkType type)
	{
		if (configId > 0 && PreloadConfigId == configId && HasPreloadedResources(type) && PreloadRoleIds != null && CheckPreloadedRoles(PreloadRoleIds, type))
		{
			return CheckPreloadedSequences(type);
		}
		return false;
	}

	public bool BeginUnloadPreloadedResources(out int configId)
	{
		configId = PreloadConfigId;
		if (IsUnloadingLinkResources)
		{
			return false;
		}
		IsUnloadingLinkResources = true;
		CancellationTokenSource? preloadCancellation = PreloadCancellation;
		PreloadedLinkType = EBattlleLinkType.Max;
		PreloadRoleIds = null;
		preloadCancellation?.Cancel();
		return true;
	}

	public void FinishUnloadPreloadedResources()
	{
		try
		{
			ClearPreloadedResourceReferences();
		}
		finally
		{
			PreloadCancellation = null;
			IsUnloadingLinkResources = false;
		}
	}

	private void ResetAnResourcesForNormal()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (PreloadConfigId == 0)
		{
			return;
		}
		Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(PreloadConfigId);
		if (linkPreloadConfig.HasValue)
		{
			LinkPreload valueOrDefault = linkPreloadConfig.GetValueOrDefault();
			if (valueOrDefault.LinkPreloadType == 0)
			{
				return;
			}
		}
		PreloadConfigId = 0;
		PreloadedLinkType = EBattlleLinkType.Max;
		ModelIdMap?.Clear();
		MorphModelIdMap?.Clear();
		OneRoleTeammateRoleId = 0;
	}

	private CustomPromise<bool> StartLinkPreload(EBattlleLinkType type, int configId, bool preloadTeam)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> val = new CustomPromise<bool>();
		if ((type != EBattlleLinkType.Normal && type != EBattlleLinkType.AnimNotify) || IsLinkPreloading || BattleLinkController.Instance.GetIsInLinkExplosion() || CheckInAnLink())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("type", type);
			buffer[1] = ("configId", configId);
			instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][StartLinkPreload]拒绝无效类型、重复加载或演出期间预加载", (ReadOnlySpan<(string, object)>)buffer);
			val.SetResult(false);
			return val;
		}
		bool canReuse = PreloadedLinkType == type && PreloadRoleIds != null;
		CancellationTokenSource cancellation = (PreloadCancellation = new CancellationTokenSource());
		PreloadedLinkType = EBattlleLinkType.Max;
		UniTaskExtensions.Forget(RunLinkPreload(type, configId, preloadTeam, canReuse, cancellation, val));
		return val;
	}

	[AsyncStateMachine(typeof(_003CRunLinkPreload_003Ed__63))]
	private UniTask RunLinkPreload(EBattlleLinkType type, int configId, bool preloadTeam, bool canReuse, CancellationTokenSource cancellation, CustomPromise<bool> completion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLinkPreload_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj.configId = configId;
		obj.preloadTeam = preloadTeam;
		obj.canReuse = canReuse;
		obj.cancellation = cancellation;
		obj.completion = completion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLinkPreload_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PrepareRoleResourceCache(List<int> roleIds, EBattlleLinkType type)
	{
		if (LinkRoleDataMap == null)
		{
			LinkRoleDataMap = new Dictionary<int, LinkRoleData>();
		}
		foreach (int roleId in roleIds)
		{
			LinkRoleDataMap[roleId] = new LinkRoleData
			{
				RoleId = roleId
			};
			Dictionary<int, int>? morphModelIdMap = MorphModelIdMap;
			if (morphModelIdMap != null && morphModelIdMap.ContainsKey(roleId))
			{
				if (LinkRoleMorphDataMap == null)
				{
					LinkRoleMorphDataMap = new Dictionary<int, LinkRoleMorphData>();
				}
				if (type != EBattlleLinkType.Normal || !LinkRoleMorphDataMap.ContainsKey(roleId))
				{
					LinkRoleMorphDataMap[roleId] = new LinkRoleMorphData
					{
						RoleId = roleId,
						LinkRoleData = new LinkRoleData
						{
							RoleId = roleId
						}
					};
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadLinkAsset_003Ed__65<>))]
	private UniTask LoadLinkAsset<T>(string path, Action<T> onLoaded, CancellationToken token) where T : UObject, IUnrealUObject
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLinkAsset_003Ed__65<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.path = path;
		obj.onLoaded = onLoaded;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLinkAsset_003Ed__65<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool PrepareAnPreloadRoles(LinkPreload config, out List<int> roleIds)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		roleIds = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		for (int i = 0; i < config.RoleIdListLength; i++)
		{
			if (!ResolveAnRole(config.RoleIdList(i), out var roleId, out var modelId))
			{
				return false;
			}
			if (dictionary.ContainsKey(roleId))
			{
				continue;
			}
			roleIds.Add(roleId);
			dictionary[roleId] = modelId;
			if (!BattleLinkDefine.MorphModelIdMap.TryGetValue(modelId, out var value))
			{
				continue;
			}
			Nullable roleConfig = BattleLinkConfig.Instance.GetRoleConfig(value);
			if (roleConfig.HasValue)
			{
				LinkCharacter value2 = roleConfig.Value;
				if (value2.RoleId == roleId)
				{
					dictionary2[roleId] = value;
					continue;
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("modelId", value);
			instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN变身模型配置不匹配", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ModelIdMap = dictionary;
		MorphModelIdMap = dictionary2;
		OneRoleTeammateRoleId = 0;
		return true;
	}

	private bool ResolveAnRole(int inputId, out int roleId, out int modelId)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		roleId = inputId;
		modelId = 0;
		if (inputId <= 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN角色Id无效", new ReadOnlySpan<(string, object)>(("inputId", (object)inputId)));
			return false;
		}
		IReadOnlyList<RoleInfo> roleList = RoleConfig.Instance.GetRoleList();
		if (roleList == null || roleList.Count == 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN角色配置列表不可用", new ReadOnlySpan<(string, object)>(("inputId", (object)inputId)));
			return false;
		}
		bool flag = NoLinq.Any<RoleInfo>((IEnumerable<RoleInfo>)roleList, (Func<RoleInfo, bool>)((RoleInfo config) => config.Id == inputId));
		if (!flag && RoleConfig.Instance.IsTrialRole(inputId))
		{
			IReadOnlyList<TrialRoleInfo> configList = ConfigTrialRoleInfoAll.GetConfigList(true);
			if (configList == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN试用角色配置列表不可用", new ReadOnlySpan<(string, object)>(("inputId", (object)inputId)));
				return false;
			}
			flag = NoLinq.Any<TrialRoleInfo>((IEnumerable<TrialRoleInfo>)configList, (Func<TrialRoleInfo, bool>)((TrialRoleInfo config) => config.Id == inputId || config.GroupId == inputId));
		}
		LinkCharacter value;
		if (!flag)
		{
			Nullable roleConfig = BattleLinkConfig.Instance.GetRoleConfig(inputId);
			if (roleConfig.HasValue)
			{
				value = roleConfig.Value;
				if (value.Id == inputId)
				{
					value = roleConfig.Value;
					if (value.RoleId == inputId)
					{
						modelId = inputId;
						return true;
					}
				}
			}
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN非角色对象缺少自映射配置", new ReadOnlySpan<(string, object)>(("inputId", (object)inputId)));
			return false;
		}
		roleId = RoleConfig.Instance.GetBaseRoleId(inputId);
		if (BattleLinkDefine.ChangeGenderMap.TryGetValue(roleId, out var value2))
		{
			Nullable mainRoleById = RoleConfig.Instance.GetMainRoleById(roleId);
			if (mainRoleById.HasValue)
			{
				MainRoleConfig valueOrDefault = mainRoleById.GetValueOrDefault();
				if (valueOrDefault.Gender != (int)PlayerInfoModel.Instance.GetPlayerGender())
				{
					roleId = value2;
				}
			}
		}
		Nullable roleConfig2 = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig2.HasValue)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN找不到RoleId配置", new ReadOnlySpan<(string, object)>(("roleId", (object)inputId)));
			return false;
		}
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId) == roleId)
			{
				EntityHandle? entityHandle = teamItem.EntityHandle;
				int? num;
				if (entityHandle == null)
				{
					num = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					num = ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetModelId());
				}
				int? num2 = num;
				modelId = num2.GetValueOrDefault();
				if (modelId != 0)
				{
					break;
				}
			}
		}
		if (modelId == 0)
		{
			(long, EntityHandle)? preloadEntityData = SceneTeamModel.Instance.GetPreloadEntityData(roleId);
			int? num3;
			if (!preloadEntityData.HasValue)
			{
				num3 = null;
			}
			else
			{
				WorldEntity? entity2 = preloadEntityData.GetValueOrDefault().Item2.Entity;
				num3 = ((entity2 == null) ? ((int?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.GetModelId());
			}
			int? num2 = num3;
			modelId = num2.GetValueOrDefault();
		}
		if (modelId == 0)
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
			if (roleDataById != null)
			{
				Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleDataById.GetRoleSkinId());
				if (roleSkinConfig.HasValue)
				{
					RoleSkin value3 = roleSkinConfig.Value;
					if (value3.RoleId == roleId)
					{
						value3 = roleSkinConfig.Value;
						modelId = value3.MeshId;
					}
				}
			}
		}
		if (modelId == 0)
		{
			RoleInfo value4 = roleConfig2.Value;
			modelId = value4.MeshId;
		}
		Nullable roleConfig3 = BattleLinkConfig.Instance.GetRoleConfig(modelId);
		if (roleConfig3.HasValue)
		{
			value = roleConfig3.Value;
			if (value.RoleId == roleId)
			{
				return true;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("roleId", roleId);
		buffer[1] = ("modelId", modelId);
		instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN角色模型缺少匹配的LinkCharacter配置", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	private bool CheckPreloadedRoles(List<int> roleIds, EBattlleLinkType type)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		foreach (int roleId in roleIds)
		{
			GetRoleConfig(roleId, type, out var linkConfig, out var battleLinkCharacter);
			int num;
			BattleLinkCharacter valueOrDefault;
			LinkCharacter val;
			if (!linkConfig.HasValue)
			{
				if (!battleLinkCharacter.HasValue)
				{
					num = 0;
				}
				else
				{
					valueOrDefault = battleLinkCharacter.GetValueOrDefault();
					num = valueOrDefault.Id;
				}
			}
			else
			{
				val = linkConfig.GetValueOrDefault();
				num = val.Id;
			}
			int num2 = num;
			if (num2 != 0)
			{
				LinkRoleData? linkRoleData = GetLinkRoleData(roleId, num2);
				int needLoadMesh;
				if (!linkConfig.HasValue)
				{
					if (!battleLinkCharacter.HasValue)
					{
						needLoadMesh = 0;
					}
					else
					{
						valueOrDefault = battleLinkCharacter.GetValueOrDefault();
						needLoadMesh = valueOrDefault.NeedLoadMesh;
					}
				}
				else
				{
					val = linkConfig.GetValueOrDefault();
					needLoadMesh = val.NeedLoadMesh;
				}
				if (CheckRoleResource(linkRoleData, needLoadMesh))
				{
					if (MorphModelIdMap == null || !MorphModelIdMap.TryGetValue(roleId, out var value))
					{
						continue;
					}
					Nullable roleConfig = BattleLinkConfig.Instance.GetRoleConfig(value);
					if (roleConfig.HasValue)
					{
						LinkRoleData? linkRoleData2 = GetLinkRoleData(roleId, value);
						val = roleConfig.Value;
						if (CheckRoleResource(linkRoleData2, val.NeedLoadMesh))
						{
							continue;
						}
					}
				}
			}
			return false;
		}
		return true;
	}

	private bool CheckRoleResource(LinkRoleData? data, int needLoadMesh)
	{
		if (data != null)
		{
			BP_SplitScreenCharacterData_C? dataAsset = data.DataAsset;
			if (dataAsset != null && ((UnrealObject)dataAsset).IsValid())
			{
				UClass? seqBpClass = data.SeqBpClass;
				if (seqBpClass != null && ((UnrealObject)seqBpClass).IsValid())
				{
					if (data.DataAsset.Cos_Pose_AnimSequence != null)
					{
						UAnimSequence? anim = data.Anim;
						if (anim == null || !((UnrealObject)anim).IsValid())
						{
							goto IL_00e3;
						}
					}
					if (needLoadMesh == 1)
					{
						USkeletalMesh? mesh = data.Mesh;
						if (mesh == null || !((UnrealObject)mesh).IsValid())
						{
							goto IL_00e3;
						}
					}
					if (data.WeaponMeshMap == null || NoLinq.All<USkeletalMesh>((IEnumerable<USkeletalMesh>)data.WeaponMeshMap.Values, (Func<USkeletalMesh, bool>)((USkeletalMesh val) => ((UnrealObject)val).IsValid())))
					{
						if (data.WeaponAnimMap != null)
						{
							return NoLinq.All<UAnimSequence>((IEnumerable<UAnimSequence>)data.WeaponAnimMap.Values, (Func<UAnimSequence, bool>)((UAnimSequence val) => ((UnrealObject)val).IsValid()));
						}
						return true;
					}
				}
			}
		}
		goto IL_00e3;
		IL_00e3:
		return false;
	}

	private bool CheckPreloadedSequences(EBattlleLinkType type)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!MainBp.HasValue || !((UnrealObject)(AActor)MainBp.GetValue()).IsValid())
		{
			return false;
		}
		switch (type)
		{
		case EBattlleLinkType.AnimNotify:
		{
			Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(PreloadConfigId);
			if (MainBp.IsT2 && linkPreloadConfig.HasValue)
			{
				LinkPreload valueOrDefault = linkPreloadConfig.GetValueOrDefault();
				if (valueOrDefault.LinkPreloadType == 1 && PreloadedSequences.TryGetValue("/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New", out ULevelSequence value3) && ((UnrealObject)value3).IsValid() && PreloadedSequences.TryGetValue("/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New", out ULevelSequence value4) && ((UnrealObject)value4).IsValid())
				{
					for (int i = 0; i < valueOrDefault.ExtraSequencePathsLength; i++)
					{
						string text = valueOrDefault.ExtraSequencePaths(i);
						if (string.IsNullOrWhiteSpace(text) || text == "None" || !PreloadedSequences.TryGetValue(text, out ULevelSequence value5) || !((UnrealObject)value5).IsValid())
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("configId", PreloadConfigId);
							buffer[1] = ("index", i);
							buffer[2] = ("path", text);
							instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink][CheckPreloadedSequences]AN额外Sequence校验失败：路径无效、未预加载或资源已失效", (ReadOnlySpan<(string, object)>)buffer);
							return false;
						}
					}
					return true;
				}
			}
			return false;
		}
		case EBattlleLinkType.Normal:
		{
			bool flag = CheckInDreamLink();
			if ((flag ? MainBp.IsT1 : MainBp.IsT2) && PreloadedSequences.TryGetValue(flag ? "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC2_Connect_Skill.SC2_Connect_Skill" : "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New", out ULevelSequence value) && ((UnrealObject)value).IsValid() && PreloadedSequences.TryGetValue(flag ? "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC3_Connect_Skill.SC3_Connect_Skill" : "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New", out ULevelSequence value2))
			{
				return ((UnrealObject)value2).IsValid();
			}
			return false;
		}
		default:
			return false;
		}
	}

	public void SetPreloadConfigId(int id)
	{
		if (BattleLinkConfig.Instance.GetLinkPreloadConfig(id).HasValue)
		{
			PreloadConfigId = id;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSplitScreenRes_003Ed__72))]
	private UniTask LoadSplitScreenRes(EBattlleLinkType type, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSplitScreenRes_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSplitScreenRes_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string ResolveCharacterDataAssetPath(int modelId, string defaultPath)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(PreloadConfigId);
		if (linkPreloadConfig.HasValue)
		{
			LinkPreload valueOrDefault = linkPreloadConfig.GetValueOrDefault();
			if (modelId > 0)
			{
				for (int i = 0; i < valueOrDefault.CharacterDataAssetOverrideMapLength; i++)
				{
					Nullable val = valueOrDefault.CharacterDataAssetOverrideMap(i);
					if (val.HasValue)
					{
						DicIntString valueOrDefault2 = val.GetValueOrDefault();
						if (valueOrDefault2.Key == modelId)
						{
							return valueOrDefault2.Value;
						}
					}
				}
				return defaultPath;
			}
		}
		return defaultPath;
	}

	[AsyncStateMachine(typeof(_003CLoadDataAsset_003Ed__74))]
	private UniTask LoadDataAsset(List<int> roleIdList, EBattlleLinkType type, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDataAsset_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj.type = type;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDataAsset_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCharacterRes_003Ed__75))]
	private UniTask LoadCharacterRes(List<int> roleIdList, EBattlleLinkType type, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCharacterRes_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj.type = type;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCharacterRes_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PushLoadCharacterResPromise(List<UniTask> promises, EBattlleLinkType type, CancellationToken token, int roleId, int? modelId = null, bool isNewLink = false)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		int num2;
		BP_SplitScreenCharacterData_C? bP_SplitScreenCharacterData_C;
		if (modelId.HasValue)
		{
			int? num = modelId;
			Dictionary<int, int>? morphModelIdMap = MorphModelIdMap;
			num2 = ((num == ((morphModelIdMap != null) ? DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)morphModelIdMap, roleId) : ((int?)null))) ? 1 : 0);
			if (num2 != 0)
			{
				bP_SplitScreenCharacterData_C = LinkRoleMorphDataMap?.GetValueOrDefault(roleId)?.LinkRoleData?.DataAsset;
				goto IL_00a1;
			}
		}
		else
		{
			num2 = 0;
		}
		bP_SplitScreenCharacterData_C = LinkRoleDataMap?.GetValueOrDefault(roleId)?.DataAsset;
		goto IL_00a1;
		IL_00a1:
		BP_SplitScreenCharacterData_C bP_SplitScreenCharacterData_C2 = bP_SplitScreenCharacterData_C;
		if (bP_SplitScreenCharacterData_C2 != null)
		{
			UClassStackOnlyPtr val = bP_SplitScreenCharacterData_C2.CharacterActorClass.Get();
			if (val.IsValid())
			{
				promises.Add(LoadRoleBp(path: UKismetSystemLibrary.GetPathName((UObject)(object)ClassExtension.ToClass(val)), roleId: roleId, modelId: modelId, token: token));
			}
			if (bP_SplitScreenCharacterData_C2.Cos_Pose_AnimSequence != null)
			{
				promises.Add(LoadAnim(path: UKismetSystemLibrary.GetPathName((UObject)(object)bP_SplitScreenCharacterData_C2.Cos_Pose_AnimSequence), roleId: roleId, modelId: modelId, token: token));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][PushLoadCharacterResPromise]找不到角色对应的DA", new ReadOnlySpan<(string, object)>(("roleid", (object)roleId)));
		}
		Nullable battleLinkCharacter = null;
		Nullable linkConfig;
		if (num2 != 0)
		{
			linkConfig = GetMorphRoleConfig(roleId);
		}
		else
		{
			GetRoleConfig(roleId, type, out linkConfig, out battleLinkCharacter);
		}
		RoleInfo valueOrDefault;
		if (linkConfig.HasValue)
		{
			LinkCharacter value = linkConfig.Value;
			if (value.NeedLoadMesh == 1)
			{
				int? num3;
				if (type != EBattlleLinkType.AnimNotify && !CheckInMechaSyncLink())
				{
					Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
					if (!roleConfig.HasValue)
					{
						num3 = null;
					}
					else
					{
						valueOrDefault = roleConfig.GetValueOrDefault();
						num3 = valueOrDefault.MeshId;
					}
				}
				else
				{
					num3 = modelId;
				}
				int? num4 = num3;
				if (num4.HasValue && num4 != 0)
				{
					SModelConfig? dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, num4.ToString());
					Nullable val2 = ((dataTableRowFromName != null) ? new Nullable(((FSoftObjectPtr)dataTableRowFromName.网格体).GetAssetPathName()) : ((Nullable)null));
					if (val2.HasValue)
					{
						Nullable val3 = val2;
						FName nAME_None = FName.NAME_None;
						if (!val3.HasValue || val3.GetValueOrDefault() != nAME_None)
						{
							promises.Add(LoadMesh(roleId, modelId, val2.ToString(), token));
						}
					}
				}
			}
			if (isNewLink)
			{
				int weaponMeshListLength = value.WeaponMeshListLength;
				int weaponAnimListLength = value.WeaponAnimListLength;
				int compNameListLength = value.CompNameListLength;
				for (int i = 0; i < weaponMeshListLength; i++)
				{
					promises.Add(LoadMesh(roleId, modelId, value.WeaponMeshList(i), token, isWeapon: true, (i < compNameListLength) ? value.CompNameList(i) : "WeaponCase"));
				}
				for (int j = 0; j < weaponAnimListLength; j++)
				{
					promises.Add(LoadAnim(roleId, modelId, value.WeaponAnimList(j), token, isWeapon: true, (j < compNameListLength) ? value.CompNameList(j) : "WeaponCase"));
				}
			}
			else if (roleId == 1105)
			{
				promises.Add(LoadMesh(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/Model/EZhezhiMaobixiaoMd10011.EZhezhiMaobixiaoMd10011", token, isWeapon: true));
				promises.Add(LoadAnim(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/BaseAnim/Maobi_CosPose.Maobi_CosPose", token, isWeapon: true));
			}
		}
		else if (battleLinkCharacter.HasValue)
		{
			BattleLinkCharacter value2 = battleLinkCharacter.Value;
			if (value2.NeedLoadMesh == 1)
			{
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
				int? num5;
				if (!roleConfig.HasValue)
				{
					num5 = null;
				}
				else
				{
					valueOrDefault = roleConfig.GetValueOrDefault();
					num5 = valueOrDefault.MeshId;
				}
				int? num6 = num5;
				if (num6 != 0)
				{
					SModelConfig? dataTableRowFromName2 = DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, num6.ToString());
					Nullable val4 = ((dataTableRowFromName2 != null) ? new Nullable(((FSoftObjectPtr)dataTableRowFromName2.网格体).GetAssetPathName()) : ((Nullable)null));
					Nullable val3 = val4;
					FName nAME_None = FName.NAME_None;
					if (!val3.HasValue || val3.GetValueOrDefault() != nAME_None)
					{
						promises.Add(LoadMesh(roleId, modelId, val4.ToString(), token));
					}
				}
			}
			if (isNewLink)
			{
				throw new UnreachableException();
			}
			if (roleId == 1105)
			{
				promises.Add(LoadMesh(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/Model/EZhezhiMaobixiaoMd10011.EZhezhiMaobixiaoMd10011", token, isWeapon: true));
				promises.Add(LoadAnim(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/BaseAnim/Maobi_CosPose.Maobi_CosPose", token, isWeapon: true));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLinkRes][BattleLinkModel][PushLoadCharacterResPromise]找不到roleId的配置", new ReadOnlySpan<(string, object)>(("roleid", (object)roleId)));
		}
	}

	private UniTask LoadMainBp(EBattlleLinkType type, CancellationToken token)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		bool checkInDreamLink = type == EBattlleLinkType.Normal && CheckInDreamLink();
		string path = (checkInDreamLink ? "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen.BP_SplitScreen_C" : "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen_New.BP_SplitScreen_New_C");
		return LoadLinkAsset<UClass>(path, (Action<UClass>)((UClass obj) =>
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			if (MainBp.HasValue)
			{
				if (MainBp.IsT1)
				{
					ActorSystem.Instance.Put("BattleLinkModel.LoadMainBp", (AActor)(object)MainBp.AsT1, (TClearFunction)null);
				}
				else if (MainBp.IsT2)
				{
					ActorSystem.Instance.Put("BattleLinkModel.LoadMainBp", (AActor)(object)MainBp.AsT2, (TClearFunction)null);
				}
			}
			MainBp.Clear();
			AActor val = ActorSystem.Instance.Get(obj.ClassStackOnlyPtr, MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
			if (checkInDreamLink)
			{
				MainBp = OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C>.op_Implicit((BP_SplitScreen_C)(object)val);
			}
			else
			{
				MainBp = OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C>.op_Implicit((BP_SplitScreen_New_C)(object)val);
			}
		}), token);
	}

	private UniTask LoadCharacterDataAsset(int roleId, int modelId, string path, CancellationToken token)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		LinkRoleData data = GetLinkRoleData(roleId, modelId);
		return LoadLinkAsset<BP_SplitScreenCharacterData_C>(path, (Action<BP_SplitScreenCharacterData_C>)((BP_SplitScreenCharacterData_C obj) =>
		{
			data.DataAsset = obj;
		}), token);
	}

	private UniTask LoadAnim(int roleId, int? modelId, string path, CancellationToken token, bool isWeapon = false, string weaponKey = "WeaponCase")
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		LinkRoleData data = GetLinkRoleData(roleId, modelId);
		return LoadLinkAsset<UAnimSequence>(path, (Action<UAnimSequence>)((UAnimSequence obj) =>
		{
			if (!isWeapon)
			{
				data.Anim = obj;
			}
			else
			{
				LinkRoleData linkRoleData = data;
				if (linkRoleData.WeaponAnimMap == null)
				{
					linkRoleData.WeaponAnimMap = new Dictionary<string, UAnimSequence>();
				}
				data.WeaponAnimMap[weaponKey] = obj;
			}
		}), token);
	}

	private UniTask LoadRoleBp(int roleId, int? modelId, string path, CancellationToken token)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		LinkRoleData data = GetLinkRoleData(roleId, modelId);
		return LoadLinkAsset<UClass>(path, (Action<UClass>)((UClass obj) =>
		{
			data.SeqBpClass = obj;
		}), token);
	}

	private UniTask LoadSeq(string path, CancellationToken token)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return LoadLinkAsset<ULevelSequence>(path, (Action<ULevelSequence>)((ULevelSequence obj) =>
		{
			PreloadedSequences[path] = obj;
			if (path == "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC3_Connect_Skill.SC3_Connect_Skill" || path == "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New")
			{
				ThreeRoleSeq = obj;
			}
			else if (path == "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC2_Connect_Skill.SC2_Connect_Skill" || path == "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New")
			{
				TwoRoleSeq = obj;
			}
		}), token);
	}

	private UniTask LoadMesh(int roleId, int? modelId, string path, CancellationToken token, bool isWeapon = false, string weaponKey = "WeaponCase")
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		LinkRoleData data = GetLinkRoleData(roleId, modelId);
		return LoadLinkAsset<USkeletalMesh>(path, (Action<USkeletalMesh>)((USkeletalMesh obj) =>
		{
			if (!isWeapon)
			{
				data.Mesh = obj;
			}
			else
			{
				LinkRoleData linkRoleData = data;
				if (linkRoleData.WeaponMeshMap == null)
				{
					linkRoleData.WeaponMeshMap = new Dictionary<string, USkeletalMesh>();
				}
				data.WeaponMeshMap[weaponKey] = obj;
			}
		}), token);
	}

	public bool CheckSplitScreenRes()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!MainBp.HasValue || !((UnrealObject)(AActor)MainBp.GetValue()).IsValid())
		{
			if (CheckInAnLink())
			{
				PreloadedLinkType = EBattlleLinkType.Max;
			}
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放分屏时资源没准备好: MainBp", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!IsThreeRoleTeam && !IsTwoRoleTeam)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]非三人或双人队伍, 播放分屏检查seq失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (CheckInAnLink())
		{
			ULevelSequence? anSeq = AnSeq;
			if (anSeq == null || !((UnrealObject)anSeq).IsValid())
			{
				PreloadedLinkType = EBattlleLinkType.Max;
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放AN分屏时资源没准备好: AnSeq", default(ReadOnlySpan<(string, object)>));
				return false;
			}
			return true;
		}
		if (IsThreeRoleTeam)
		{
			ULevelSequence? threeRoleSeq = ThreeRoleSeq;
			if (threeRoleSeq == null || !((UnrealObject)threeRoleSeq).IsValid())
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放分屏时资源没准备好: ThreeRoleSeq", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		if (IsTwoRoleTeam)
		{
			ULevelSequence? twoRoleSeq = TwoRoleSeq;
			if (twoRoleSeq == null || !((UnrealObject)twoRoleSeq).IsValid())
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放分屏时资源没准备好: TwoRoleSeq", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return true;
	}

	private void InitMainBp()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (MainBp.HasValue)
		{
			InstanceId = CreatureModel.Instance.GetInstanceId();
			if (MainBp.IsT1)
			{
				BP_SplitScreen_C asT = MainBp.AsT1;
				asT.End();
				FHitResult val = new FHitResult();
				((AActor)asT).D_K2_SetActorLocation(new FVectorDouble(0.0, 0.0, -3000.0), false, ref val, false);
				((AActor)asT).SetActorHiddenInGame(true);
			}
			else
			{
				BP_SplitScreen_New_C asT2 = MainBp.AsT2;
				asT2.End();
				FHitResult val2 = new FHitResult();
				((AActor)asT2).D_K2_SetActorLocation(new FVectorDouble(0.0, 0.0, -3000.0), false, ref val2, false);
				((AActor)asT2).SetActorHiddenInGame(true);
			}
		}
	}

	public void ResetMainBp()
	{
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		if (!MainBp.HasValue)
		{
			return;
		}
		List<UChildActorComponent> list2;
		if (MainBp.IsT1)
		{
			BP_SplitScreen_C asT = MainBp.AsT1;
			asT.Reset();
			if (IsThreeRoleTeam)
			{
				asT.E_LinkPos_1 = 0f;
				asT.E_LinkPos_2 = 0.5f;
				asT.E_LinkPos_3 = 1f;
			}
			else
			{
				asT.E_LinkPos_1 = 1f;
				asT.E_LinkPos_2 = 0f;
			}
			int num = 2;
			List<UChildActorComponent> list = new List<UChildActorComponent>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<UChildActorComponent> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = asT.CharacterActor_1;
			num2++;
			span[num2] = asT.CharacterActor_2;
			list2 = list;
			if (IsThreeRoleTeam)
			{
				list2.Add(asT.CharacterActor_3);
			}
		}
		else
		{
			BP_SplitScreen_New_C asT2 = MainBp.AsT2;
			asT2.Reset();
			if (IsThreeRoleTeam)
			{
				asT2.E_LinkPos_1 = 0f;
				asT2.E_LinkPos_2 = 0.5f;
				asT2.E_LinkPos_3 = 1f;
			}
			else
			{
				asT2.E_LinkPos_1 = 1f;
				asT2.E_LinkPos_2 = 0f;
			}
			int num2 = 2;
			List<UChildActorComponent> list3 = new List<UChildActorComponent>(num2);
			CollectionsMarshal.SetCount(list3, num2);
			Span<UChildActorComponent> span = CollectionsMarshal.AsSpan(list3);
			int num = 0;
			span[num] = asT2.CharacterActor_1;
			num++;
			span[num] = asT2.CharacterActor_2;
			list2 = list3;
			if (IsThreeRoleTeam)
			{
				list2.Add(asT2.CharacterActor_3);
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			if (i >= RoleIdList.Count)
			{
				continue;
			}
			int roleId = RoleIdList[i];
			int currentModelId = GetCurrentModelId(roleId);
			LinkRoleData linkRoleData = GetLinkRoleData(roleId, currentModelId);
			UClass val = linkRoleData?.SeqBpClass;
			UChildActorComponent val2 = list2[i];
			if (val2 != null)
			{
				val2.SetChildActorClass(TSubclassOf<AActor>.op_Implicit(val));
			}
			object obj;
			if (val2 == null)
			{
				obj = null;
			}
			else
			{
				AActor childActor = val2.ChildActor;
				obj = ((childActor != null) ? childActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
			}
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)((obj is USkeletalMeshComponent) ? obj : null);
			if (val3 != null)
			{
				USkeletalMesh val4 = linkRoleData?.Mesh;
				if (val4 != null)
				{
					((USkinnedMeshComponent)val3).SetSkeletalMesh(val4, true);
				}
				Dictionary<string, USkeletalMesh> dictionary = linkRoleData?.WeaponMeshMap;
				if (dictionary != null)
				{
					foreach (KeyValuePair<string, USkeletalMesh> item in dictionary)
					{
						USkeletalMeshComponent val5 = null;
						object obj2;
						if (val2 == null)
						{
							obj2 = null;
						}
						else
						{
							AActor childActor2 = val2.ChildActor;
							obj2 = ((childActor2 != null) ? childActor2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass())) : null);
						}
						TArray<UActorComponent> val6 = (TArray<UActorComponent>)obj2;
						if (val6 != null)
						{
							for (int j = 0; j < val6.Num(); j++)
							{
								UActorComponent val7 = val6.Get(j);
								USkeletalMeshComponent val8 = (USkeletalMeshComponent)(object)((val7 is USkeletalMeshComponent) ? val7 : null);
								if (val8 != null && ((UnrealUObject)val8).GetName() == item.Key)
								{
									val5 = val8;
									break;
								}
							}
						}
						if (val5 != null)
						{
							((USkinnedMeshComponent)val5).SetSkeletalMesh(item.Value, true);
							((USceneComponent)val5).SetVisibility(true, false);
							((UActorComponent)val5).SetActive(true, false);
						}
					}
				}
			}
			BP_SplitScreenCharacterData_C bP_SplitScreenCharacterData_C = linkRoleData?.DataAsset;
			if (bP_SplitScreenCharacterData_C != null)
			{
				SetMainBpProp(i, roleId, bP_SplitScreenCharacterData_C);
			}
		}
	}

	private void SetMainBpProp(int index, int roleId, BP_SplitScreenCharacterData_C dataAsset)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (!MainBp.HasValue)
		{
			return;
		}
		if (MainBp.IsT1)
		{
			BP_SplitScreen_C asT = MainBp.AsT1;
			switch (index)
			{
			case 0:
				asT.PointLight1_Location = dataAsset.PointLight_Location;
				asT.PointLight1_ToonLightColor = dataAsset.PointLight_Color;
				asT.EyeLightSimulation_Color1 = dataAsset.EyeLightSimulation_Color;
				break;
			case 1:
				asT.PointLight2_Location = dataAsset.PointLight_Location;
				asT.PointLight2_ToonLightColor = dataAsset.PointLight_Color;
				asT.EyeLightSimulation_Color2 = dataAsset.EyeLightSimulation_Color;
				break;
			case 2:
				asT.PointLight3_Location = dataAsset.PointLight_Location;
				asT.PointLight3_ToonLightColor = dataAsset.PointLight_Color;
				asT.EyeLightSimulation_Color3 = dataAsset.EyeLightSimulation_Color;
				break;
			}
			return;
		}
		BP_SplitScreen_New_C asT2 = MainBp.AsT2;
		switch (index)
		{
		case 0:
			asT2.PointLight1_Location = dataAsset.PointLight_Location;
			asT2.PointLight1_ToonLightColor = dataAsset.PointLight_Color;
			asT2.EyeLightSimulation_Color1 = dataAsset.EyeLightSimulation_Color;
			asT2.LightYaw1 = dataAsset.LightYaw;
			asT2.FaceLightYaw1 = dataAsset.FaceLightYaw;
			asT2.RoleId1 = roleId;
			break;
		case 1:
			asT2.PointLight2_Location = dataAsset.PointLight_Location;
			asT2.PointLight2_ToonLightColor = dataAsset.PointLight_Color;
			asT2.EyeLightSimulation_Color2 = dataAsset.EyeLightSimulation_Color;
			asT2.LightYaw2 = dataAsset.LightYaw;
			asT2.FaceLightYaw2 = dataAsset.FaceLightYaw;
			asT2.RoleId2 = roleId;
			break;
		case 2:
			asT2.PointLight3_Location = dataAsset.PointLight_Location;
			asT2.PointLight3_ToonLightColor = dataAsset.PointLight_Color;
			asT2.EyeLightSimulation_Color3 = dataAsset.EyeLightSimulation_Color;
			asT2.LightYaw3 = dataAsset.LightYaw;
			asT2.FaceLightYaw3 = dataAsset.FaceLightYaw;
			asT2.RoleId3 = roleId;
			break;
		}
	}

	private void SetRoleAnim(int roleId, UChildActorComponent childActorComp, bool isPreload)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		AActor childActor = childActorComp.ChildActor;
		if (!((UnrealObject)childActor).IsValid())
		{
			return;
		}
		UActorComponent componentByClass = childActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		USkeletalMeshComponent val = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
		if (val == null)
		{
			return;
		}
		UAnimInstance val2 = val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) ?? val.GetAnimInstance();
		int currentModelId = GetCurrentModelId(roleId);
		LinkRoleData linkRoleData = GetLinkRoleData(roleId, currentModelId);
		if (isPreload)
		{
			UAnimSequence val3 = linkRoleData?.Anim;
			UAnimMontage val4 = ((val2 != null) ? val2.PlaySlotAnimationAsDynamicMontage((UAnimSequenceBase)(object)val3, SequenceDefine.ABP_Seq_Slot_Name, 0f, 0f, 1f, 1, -1f, 0f, true) : null);
			if (val4 != null)
			{
				if (val2 != null)
				{
					val2.Montage_Pause(val4);
				}
				if (linkRoleData != null)
				{
					linkRoleData.Montage = val4;
				}
			}
			return;
		}
		UAnimMontage val5 = linkRoleData?.Montage;
		if (val5 != null)
		{
			if (val2 != null)
			{
				val2.Montage_Resume(val5);
			}
			linkRoleData.Montage = null;
		}
		Dictionary<string, UAnimSequence> dictionary = linkRoleData?.WeaponAnimMap;
		if (dictionary == null)
		{
			return;
		}
		foreach (var (text2, val7) in dictionary)
		{
			USkeletalMeshComponent val8 = null;
			TArray<UActorComponent> val9 = childActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass()));
			for (int i = 0; i < val9.Num(); i++)
			{
				UActorComponent val10 = val9.Get(i);
				USkeletalMeshComponent val11 = (USkeletalMeshComponent)(object)((val10 is USkeletalMeshComponent) ? val10 : null);
				if (val11 != null && ((UnrealUObject)val11).GetName() == text2)
				{
					val8 = val11;
					break;
				}
			}
			if (val8 != null)
			{
				val8.PlayAnimation((UAnimationAsset)(object)val7, false);
			}
		}
	}

	private bool IsRoleMorphing(int roleId)
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (roleId == RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId))
			{
				EntityHandle? entityHandle = teamItem.EntityHandle;
				object obj;
				if (entityHandle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterMorphComponent>() : null);
				}
				return ((CharacterMorphComponent)obj)?.IsMorphingFirstType() ?? false;
			}
		}
		return false;
	}

	public void PlayRoleAnim(bool isPreload = false)
	{
		if (!MainBp.HasValue)
		{
			return;
		}
		if (MainBp.IsT1)
		{
			BP_SplitScreen_C asT = MainBp.AsT1;
			SetRoleAnim(RoleIdList[0], asT.CharacterActor_1, isPreload);
			SetRoleAnim(RoleIdList[1], asT.CharacterActor_2, isPreload);
			if (IsThreeRoleTeam)
			{
				SetRoleAnim(RoleIdList[2], asT.CharacterActor_3, isPreload);
			}
		}
		else
		{
			BP_SplitScreen_New_C asT2 = MainBp.AsT2;
			SetRoleAnim(RoleIdList[0], asT2.CharacterActor_1, isPreload);
			SetRoleAnim(RoleIdList[1], asT2.CharacterActor_2, isPreload);
			if (IsThreeRoleTeam)
			{
				SetRoleAnim(RoleIdList[2], asT2.CharacterActor_3, isPreload);
			}
		}
	}

	public void PlayRoleLinkAudio()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		switch (BattleLinkType)
		{
		case EBattlleLinkType.AnimNotify:
			PlayCurrentRoleLinkAudio();
			break;
		case EBattlleLinkType.Normal:
		{
			Nullable activityConfig = DreamLinkConfig.Instance.GetActivityConfig(102600001);
			if (!activityConfig.HasValue)
			{
				break;
			}
			RogueWhiteCat valueOrDefault = activityConfig.GetValueOrDefault();
			int firstWhiteCatDungeonId = valueOrDefault.FirstWhiteCatDungeonId;
			if (IsThreeRoleTeam && InstanceId == firstWhiteCatDungeonId)
			{
				bool flag = true;
				int[] array = valueOrDefault.PlotRoleLinkTeam();
				foreach (int roleId in RoleIdList)
				{
					flag = flag && Array.IndexOf(array, roleId) >= 0;
				}
				if (flag)
				{
					string plotRoleLinkAudio = valueOrDefault.PlotRoleLinkAudio;
					AudioSystem.Instance.PostEvent(plotRoleLinkAudio);
					break;
				}
			}
			PlayCurrentRoleLinkAudio();
			break;
		}
		}
	}

	private void PlayCurrentRoleLinkAudio()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerRoleId < 0)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)43, "[BattleLink]播放Link语音时获取当前角色失败", new ReadOnlySpan<(string, object)>(("RoleId", (object)PlayerRoleId)));
			return;
		}
		int roleId = ((OneRoleTeammateRoleId != 0) ? OneRoleTeammateRoleId : PlayerRoleId);
		GetRoleConfig(roleId, out var linkConfig, out var battleLinkCharacter, checkMorph: true);
		if (!linkConfig.HasValue && !battleLinkCharacter.HasValue)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)43, "[BattleLink]播放Link语音时获取当前角色配置失败", new ReadOnlySpan<(string, object)>(("RoleId", (object)PlayerRoleId)));
			return;
		}
		string roleLinkAudio;
		if (!linkConfig.HasValue)
		{
			BattleLinkCharacter value = battleLinkCharacter.Value;
			roleLinkAudio = value.RoleLinkAudio;
		}
		else
		{
			LinkCharacter value2 = linkConfig.Value;
			roleLinkAudio = value2.RoleLinkAudio;
		}
		string text = roleLinkAudio;
		if (!string.IsNullOrEmpty(text))
		{
			AudioSystem.Instance.PostEvent(text);
		}
	}

	public void InitBeforeStart()
	{
		if (MainBp.HasValue && MainBp.IsT2)
		{
			BP_SplitScreen_New_C asT = MainBp.AsT2;
			if (IsThreeRoleTeam)
			{
				asT.IsThree = true;
				asT.Width = 38f;
			}
			else
			{
				asT.IsThree = false;
				asT.Width = 28f;
			}
		}
	}

	public OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> GetSplitScreenMainBp()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return MainBp;
	}

	public ULevelSequence? GetSplitScreenSeq()
	{
		switch (BattleLinkType)
		{
		case EBattlleLinkType.AnimNotify:
			return AnSeq;
		default:
			return null;
		case EBattlleLinkType.Normal:
			if (IsThreeRoleTeam)
			{
				return ThreeRoleSeq;
			}
			if (IsTwoRoleTeam)
			{
				return TwoRoleSeq;
			}
			return null;
		}
	}

	public int GetLinkDuration()
	{
		if (LinkDuration.HasValue)
		{
			return LinkDuration.Value;
		}
		LinkDuration = ConfigCommonParamById.GetIntConfig("LinkPrepareDuration").Value;
		return LinkDuration.Value;
	}

	public bool CheckInBattleLink()
	{
		if (!CheckInNewBattleLink() && !CheckInDreamLink())
		{
			return CheckInSpecialBattleLink();
		}
		return true;
	}

	public bool CheckInNewBattleLink()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (NewLinkGmTest && PreloadConfigId == 0)
		{
			return true;
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		InstanceDungeon val;
		if (config.HasValue)
		{
			val = config.GetValueOrDefault();
			if (val.InstSubType == 0)
			{
				goto IL_0095;
			}
		}
		if (linkParam.HasValue)
		{
			LinkParam value = linkParam.Value;
			int[] array = value.InstSubTypeList();
			val = config.Value;
			if (Array.IndexOf(array, val.InstSubType) >= 0)
			{
				return true;
			}
		}
		goto IL_0095;
		IL_0095:
		return false;
	}

	public bool CheckInDreamLink()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 23)
			{
				return true;
			}
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("LinkInstanceIds");
		if (intArrayConfig != null)
		{
			for (int i = 0; i < intArrayConfig.Count; i++)
			{
				if (intArrayConfig[i] == instanceId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckInSpecialBattleLink()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (NewLinkGmTest && PreloadConfigId != 0)
		{
			return true;
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		InstanceDungeon val;
		if (config.HasValue)
		{
			val = config.GetValueOrDefault();
			if (val.Id == 0)
			{
				goto IL_0095;
			}
		}
		if (linkParam.HasValue)
		{
			LinkParam value = linkParam.Value;
			int[] array = value.InstIdList();
			val = config.Value;
			if (Array.IndexOf(array, val.Id) >= 0)
			{
				return true;
			}
		}
		goto IL_0095;
		IL_0095:
		return false;
	}

	public bool CheckInMechaSyncLink()
	{
		if (NewLinkGmTest && PreloadConfigId == 0)
		{
			return true;
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		return MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(instanceId).HasValue;
	}

	public string GetSpecialLinkEnergyButton()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.Id != 0 && linkParam.HasValue)
			{
				LinkParam valueOrDefault = linkParam.GetValueOrDefault();
				int[] array = valueOrDefault.InstIdList();
				value = config.Value;
				if (Array.IndexOf(array, value.Id) >= 0)
				{
					Dictionary<int, string> dictionary = valueOrDefault.LinkEnergyButtonMap();
					value = config.Value;
					return dictionary.GetValueOrDefault(value.Id) ?? string.Empty;
				}
			}
		}
		return string.Empty;
	}

	public bool IsNewLinkGmTest()
	{
		return NewLinkGmTest;
	}

	public void SetNewLinkGmTest(bool isGmTest)
	{
		NewLinkGmTest = isGmTest;
	}

	public ELinkStatus GetLinkStatus()
	{
		return LinkStatus;
	}

	public bool CanUseLinkSkill(int? entityId = null)
	{
		if (LinkStatus != ELinkStatus.Ready && LinkStatus != ELinkStatus.Link)
		{
			return false;
		}
		if (IsLinkSkillInCd)
		{
			return false;
		}
		int? num = entityId ?? ((ObjectBase)(SceneTeamModel.Instance.GetCurrentEntity?.Entity?)).Id;
		if (num.HasValue && !HasLinkEntityId(num.Value))
		{
			return true;
		}
		return false;
	}

	public void ResetLinkSkillStatus()
	{
		SetLinkSkillInCd(isInCd: false);
		LinkEntityIds = null;
	}

	public void ForceStopLinkForResourceUnload()
	{
		LinkStatus = ELinkStatus.None;
		NewLinkStatus = ENewLinkStatus.None;
		NewLinkId = 0;
		ResetLinkSkillStatus();
		EventSystem.Instance.Emit(EEventName.OnBattleLinkStatusChanged, ELinkStatus.None);
		EventSystem.Instance.Emit(EEventName.OnNewLinkStatusChanged, ENewLinkStatus.None);
	}

	public void UpdateLinkStatus(ELinkStatus status, double? param = null)
	{
		LinkStatus = status;
		SetLinkSkillInCd(isInCd: false);
		switch (status)
		{
		case ELinkStatus.None:
			LinkEntityIds = null;
			BattleLinkController.Instance.StopLink();
			BattleLinkController.Instance.SetMessageId(null);
			break;
		case ELinkStatus.Ready:
			LinkEntityIds = null;
			break;
		case ELinkStatus.Link:
		{
			double startTime = param ?? Time.Instance.Now;
			BattleLinkController.Instance.StartLink(startTime);
			break;
		}
		case ELinkStatus.Explosion:
			BattleLinkController.Instance.StartLinkExplosion();
			break;
		}
		EventSystem.Instance.Emit(EEventName.OnBattleLinkStatusChanged, status);
	}

	public void HandleLinkingStateNotify(LinkingStateNotify notify)
	{
		BattleLinkController.Instance.SetMessageId(notify.ContextId);
		if (notify.Step == 0)
		{
			UpdateLinkStatus(ELinkStatus.Ready);
		}
		else if (IsThreeRoleTeam || IsTwoRoleTeam)
		{
			if ((IsThreeRoleTeam && notify.Step < 3) || (IsTwoRoleTeam && notify.Step < 2))
			{
				UpdateLinkStatus(ELinkStatus.Link, notify.TimeStamp);
			}
			else
			{
				UpdateLinkStatus(ELinkStatus.Explosion);
			}
		}
		else
		{
			UpdateLinkStatus(ELinkStatus.None);
		}
	}

	public void HandleLinkExitNotify(LinkExitNotify notify)
	{
		UpdateLinkStatus(ELinkStatus.None);
	}

	public void AddLinkEntityId(int entityId)
	{
		if (LinkEntityIds == null)
		{
			LinkEntityIds = new List<int>();
		}
		if (!LinkEntityIds.Contains(entityId))
		{
			LinkEntityIds.Add(entityId);
		}
		SetLinkSkillInCd(isInCd: true);
	}

	public bool HasLinkEntityId(int entityId)
	{
		List<int>? linkEntityIds = LinkEntityIds;
		if (linkEntityIds != null && linkEntityIds.Contains(entityId))
		{
			return true;
		}
		return false;
	}

	public void SetLinkSkillInCd(bool isInCd)
	{
		if (IsLinkSkillInCd != isInCd)
		{
			IsLinkSkillInCd = isInCd;
			BattleLinkController.Instance.SetPlayerUltraSkillEnable(!isInCd);
		}
	}

	public void HandleNewLinkStateNotify(NewLinkNotify notify, CombatCommon? combatCommon)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		ENewLinkStatus eNewLinkStatus = (ENewLinkStatus)notify.Current;
		if (NewLinkStatus == ENewLinkStatus.Burst && eNewLinkStatus != ENewLinkStatus.Burst)
		{
			BattleLinkController.Instance.OnExitLinkBurst();
		}
		NewLinkStatus = eNewLinkStatus;
		NewLinkId = notify.LinkId;
	}

	public ENewLinkStatus GetNewLinkStatus()
	{
		return NewLinkStatus;
	}

	public Nullable GetLinkConfig()
	{
		return BattleLinkConfig.Instance.GetLinkDataConfig(NewLinkId);
	}

	public int GetNewLinkId()
	{
		return NewLinkId;
	}

	public bool CheckInAnLink()
	{
		return BattleLinkType == EBattlleLinkType.AnimNotify;
	}

	public bool HasPreloadedResources(EBattlleLinkType type)
	{
		if (type != EBattlleLinkType.Max && PreloadedLinkType == type)
		{
			return !IsLinkPreloading;
		}
		return false;
	}

	public bool PrepareAnLink(List<int> configuredRoleIds, string seqPath, int roleCount)
	{
		if (CheckInAnLink() || !HasPreloadedResources(EBattlleLinkType.AnimNotify))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN预加载未完成或类型不匹配", new ReadOnlySpan<(string, object)>(("loadedType", (object)PreloadedLinkType)));
			return false;
		}
		if (roleCount < 2 || roleCount > 3 || roleCount != configuredRoleIds.Count)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN人数与角色配置不一致", new ReadOnlySpan<(string, object)>(("roleCount", (object)roleCount)));
			return false;
		}
		List<int> list = new List<int>(roleCount);
		foreach (int configuredRoleId in configuredRoleIds)
		{
			if (!ResolveAnRole(configuredRoleId, out var roleId, out var _))
			{
				return false;
			}
			List<int>? preloadRoleIds = PreloadRoleIds;
			if (preloadRoleIds == null || !preloadRoleIds.Contains(roleId))
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN角色未预加载", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
				return false;
			}
			if (list.Contains(roleId))
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN角色经性别转换后重复", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
				return false;
			}
			list.Add(roleId);
		}
		if (string.IsNullOrEmpty(seqPath))
		{
			seqPath = ((roleCount == 3) ? "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New" : "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New");
		}
		if (!PreloadedSequences.TryGetValue(seqPath, out ULevelSequence value) || !((UnrealObject)value).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("预加载Id", PreloadConfigId);
			buffer[1] = ("Seq资源路径", seqPath);
			instance.Error((ELogModule)35, (ELogAuthor)18, "[BattleLink]帧事件Link使用的Sequence未预加载", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!CheckPreloadedRoles(list, EBattlleLinkType.AnimNotify) || !CheckPreloadedSequences(EBattlleLinkType.AnimNotify))
		{
			PreloadedLinkType = EBattlleLinkType.Max;
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN预加载资源已失效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		BattleLinkType = EBattlleLinkType.AnimNotify;
		AnSeq = value;
		SetRoleIdList(list);
		return true;
	}

	public void ResetBattleLinkType()
	{
		if (CheckInAnLink())
		{
			RoleIdList = null;
			IsTwoRoleTeam = false;
			IsThreeRoleTeam = false;
			PlayerRoleId = -1;
		}
		BattleLinkType = EBattlleLinkType.Normal;
		AnSeq = null;
	}

	private void GetRoleConfig(int roleId, out Nullable linkConfig, out Nullable battleLinkCharacter, bool checkMorph = false)
	{
		GetRoleConfig(roleId, BattleLinkType, out linkConfig, out battleLinkCharacter, checkMorph);
	}

	private void GetRoleConfig(int roleId, EBattlleLinkType type, out Nullable linkConfig, out Nullable battleLinkCharacter, bool checkMorph = false)
	{
		if (type != EBattlleLinkType.Normal)
		{
			if (type != EBattlleLinkType.AnimNotify)
			{
				linkConfig = null;
				battleLinkCharacter = null;
				return;
			}
		}
		else if (!CheckInNewBattleLink() && !CheckInSpecialBattleLink())
		{
			linkConfig = null;
			battleLinkCharacter = DreamLinkConfig.Instance.GetRoleConfig(roleId);
			return;
		}
		int id = (checkMorph ? GetCurrentModelId(roleId) : (ModelIdMap?.GetValueOrDefault(roleId) ?? 0));
		linkConfig = BattleLinkConfig.Instance.GetRoleConfig(id);
		battleLinkCharacter = null;
	}

	private Nullable GetMorphRoleConfig(int roleId)
	{
		int id = MorphModelIdMap?.GetValueOrDefault(roleId) ?? 0;
		return BattleLinkConfig.Instance.GetRoleConfig(id);
	}

	private LinkRoleData? GetLinkRoleData(int roleId, int? modelId = null)
	{
		if (modelId.HasValue && modelId != 0 && (MorphModelIdMap?.GetValueOrDefault(roleId) ?? 0) == modelId)
		{
			return LinkRoleMorphDataMap?.GetValueOrDefault(roleId)?.LinkRoleData;
		}
		return LinkRoleDataMap?.GetValueOrDefault(roleId);
	}

	private int GetCurrentModelId(int roleId)
	{
		Dictionary<int, int>? morphModelIdMap = MorphModelIdMap;
		if (morphModelIdMap != null && morphModelIdMap.ContainsKey(roleId) && IsRoleMorphing(roleId))
		{
			return MorphModelIdMap[roleId];
		}
		return ModelIdMap?.GetValueOrDefault(roleId) ?? 0;
	}

	public static BattleLinkModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BattleLinkModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleLinkModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
