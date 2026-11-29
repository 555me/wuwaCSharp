using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelScene
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearCoreAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScene _003C_003E4__this;

		public UniTaskCompletionSource completion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScene visualNovelScene = _003C_003E4__this;
			try
			{
				List<VisualNovelCharacter> list = default;
				List<UniTask> list2 = default;
				if (num != 0)
				{
					list = new List<VisualNovelCharacter>(visualNovelScene.Characters.Values);
					list2 = new List<UniTask>(list.Count);
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						List<VisualNovelCharacter>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								VisualNovelCharacter current = enumerator.Current;
								list2.Add(visualNovelScene.RemoveCharacterAsync(current));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list2);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearCoreAsync_003Ed__29>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						visualNovelScene.ClearCompletion = null;
						completion.TrySetResult();
					}
				}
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
	private struct _003CDestroyCoreAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScene _003C_003E4__this;

		public UniTaskCompletionSource completion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScene visualNovelScene = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = visualNovelScene.ClearAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyCoreAsync_003Ed__31>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						try
						{
							visualNovelScene.Background?.Destroy();
						}
						finally
						{
							if (num < 0)
							{
								completion.TrySetResult();
							}
						}
					}
				}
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
	private struct _003CRemoveCharacterCoreAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScene _003C_003E4__this;

		public VisualNovelCharacter character;

		public int characterId;

		public UniTaskCompletionSource completion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScene visualNovelScene = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = visualNovelScene.ReleaseCharacter(character);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveCharacterCoreAsync_003Ed__25>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						if (visualNovelScene.Characters.TryGetValue(characterId, out VisualNovelCharacter value) && value == character)
						{
							visualNovelScene.Characters.Remove(characterId);
						}
						visualNovelScene.CharacterOrders.Remove(character);
						visualNovelScene.CharacterCustomLayers.Remove(character);
						visualNovelScene.CharacterRemovals.Remove(character);
						visualNovelScene.RefreshCharacterOrder();
						completion.TrySetResult();
					}
				}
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

	private readonly Func<int, VisualNovelCharacter?> AcquireCharacter;

	private readonly Func<VisualNovelCharacter, UniTask> ReleaseCharacter;

	private readonly Func<IReadOnlyList<int>, UniTask>? PrepareCharacters;

	private readonly VisualNovelBackground? Background;

	private readonly Action<IReadOnlyList<VisualNovelCharacter>>? ApplyCharacterOrder;

	private readonly Dictionary<int, VisualNovelCharacter> Characters = new Dictionary<int, VisualNovelCharacter>();

	private readonly Dictionary<VisualNovelCharacter, UniTaskCompletionSource> CharacterRemovals = new Dictionary<VisualNovelCharacter, UniTaskCompletionSource>();

	private readonly Dictionary<VisualNovelCharacter, int> CharacterOrders = new Dictionary<VisualNovelCharacter, int>();

	private readonly Dictionary<VisualNovelCharacter, int> CharacterCustomLayers = new Dictionary<VisualNovelCharacter, int>();

	private UniTaskCompletionSource? ClearCompletion;

	private UniTaskCompletionSource? DestroyCompletion;

	private int NextCharacterOrder;

	private bool IsDestroyed;

	public VisualNovelScene()
		: this((int _) => (VisualNovelCharacter?)null, (VisualNovelCharacter character) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			character.Destroy();
			return UniTask.CompletedTask;
		})
	{
	}

	public VisualNovelScene(Func<int, VisualNovelCharacter?> acquireCharacter, Func<VisualNovelCharacter, UniTask> releaseCharacter, VisualNovelBackground? background = null, Action<IReadOnlyList<VisualNovelCharacter>>? applyCharacterOrder = null, Func<IReadOnlyList<int>, UniTask>? prepareCharacters = null)
	{
		AcquireCharacter = acquireCharacter;
		ReleaseCharacter = releaseCharacter;
		PrepareCharacters = prepareCharacters;
		Background = background;
		ApplyCharacterOrder = applyCharacterOrder;
	}

	public VisualNovelCharacter? GetCharacter(int characterId)
	{
		VisualNovelCharacter valueOrDefault = Characters.GetValueOrDefault(characterId);
		if (valueOrDefault == null || CharacterRemovals.ContainsKey(valueOrDefault))
		{
			return null;
		}
		return valueOrDefault;
	}

	public bool TryGetCharacterRemoval(int characterId, out UniTask removal)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (Characters.TryGetValue(characterId, out VisualNovelCharacter value) && CharacterRemovals.TryGetValue(value, out UniTaskCompletionSource value2))
		{
			removal = value2.Task;
			return true;
		}
		removal = UniTask.CompletedTask;
		return false;
	}

	public UniTask PrepareAsync(VisualNovelItem item)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (PrepareCharacters == null || IsDestroyed || ClearCompletion != null)
		{
			return UniTask.CompletedTask;
		}
		List<int> list = new List<int>();
		CollectEnterCharacterIds(item.StartPerformances, list);
		CollectEnterCharacterIds(item.EndPerformances, list);
		foreach (VisualNovelOption option in item.Options)
		{
			CollectEnterCharacterIds(option.Performances, list);
		}
		if (list.Count <= 0)
		{
			return UniTask.CompletedTask;
		}
		return PrepareCharacters(list);
	}

	private static void CollectEnterCharacterIds(IReadOnlyList<IVisualNovelPerformanceBase>? performances, List<int> characterIds)
	{
		if (performances == null)
		{
			return;
		}
		foreach (IVisualNovelPerformanceBase performance in performances)
		{
			IVisualNovelPerformanceEnter val = (IVisualNovelPerformanceEnter)(object)((performance is IVisualNovelPerformanceEnter) ? performance : null);
			if (val != null)
			{
				characterIds.Add(val.WhoId);
			}
		}
	}

	public IEnumerable<VisualNovelCharacter> GetCharacters()
	{
		foreach (VisualNovelCharacter value in Characters.Values)
		{
			if (!CharacterRemovals.ContainsKey(value))
			{
				yield return value;
			}
		}
	}

	public VisualNovelBackground? GetBackground()
	{
		return Background;
	}

	public void SetCharacterCustomLayer(VisualNovelCharacter character, int customLayer)
	{
		int? characterId = character.CharacterId;
		if (characterId.HasValue && Characters.TryGetValue(characterId.Value, out VisualNovelCharacter value) && value == character && !CharacterRemovals.ContainsKey(character))
		{
			CharacterCustomLayers[character] = customLayer;
			RefreshCharacterOrder();
		}
	}

	public void ResetCharacterCustomLayers()
	{
		if (CharacterCustomLayers.Count != 0)
		{
			CharacterCustomLayers.Clear();
			RefreshCharacterOrder();
		}
	}

	public VisualNovelCharacter? CreateCharacter(int characterId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyed || ClearCompletion != null)
		{
			return null;
		}
		if (Characters.ContainsKey(characterId))
		{
			return GetCharacter(characterId);
		}
		VisualNovelCharacter visualNovelCharacter = AcquireCharacter(characterId);
		if (visualNovelCharacter == null)
		{
			return null;
		}
		if (!visualNovelCharacter.Load(characterId))
		{
			UniTaskExtensions.Forget(ReleaseCharacter(visualNovelCharacter));
			return null;
		}
		Characters.Add(characterId, visualNovelCharacter);
		CharacterOrders.Add(visualNovelCharacter, NextCharacterOrder++);
		RefreshCharacterOrder();
		return visualNovelCharacter;
	}

	public UniTask RemoveCharacterAsync(VisualNovelCharacter character)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterRemovals.TryGetValue(character, out UniTaskCompletionSource value))
		{
			return value.Task;
		}
		int? characterId = character.CharacterId;
		if (!characterId.HasValue || !Characters.TryGetValue(characterId.Value, out VisualNovelCharacter value2) || value2 != character)
		{
			return UniTask.CompletedTask;
		}
		UniTaskCompletionSource val = new UniTaskCompletionSource();
		CharacterRemovals.Add(character, val);
		return RemoveCharacterCoreAsync(characterId.Value, character, val);
	}

	[AsyncStateMachine(typeof(_003CRemoveCharacterCoreAsync_003Ed__25))]
	private UniTask RemoveCharacterCoreAsync(int characterId, VisualNovelCharacter character, UniTaskCompletionSource completion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveCharacterCoreAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj.character = character;
		obj.completion = completion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveCharacterCoreAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCharacterOrder()
	{
		if (ApplyCharacterOrder == null)
		{
			return;
		}
		List<VisualNovelCharacter> list = new List<VisualNovelCharacter>(Characters.Count);
		foreach (VisualNovelCharacter value in Characters.Values)
		{
			if (!CharacterRemovals.ContainsKey(value))
			{
				list.Add(value);
			}
		}
		list.Sort(CompareCharacterOrder);
		ApplyCharacterOrder(list);
	}

	private int CompareCharacterOrder(VisualNovelCharacter left, VisualNovelCharacter right)
	{
		int valueOrDefault = CharacterCustomLayers.GetValueOrDefault(left, 0);
		int valueOrDefault2 = CharacterCustomLayers.GetValueOrDefault(right, 0);
		int num = valueOrDefault.CompareTo(valueOrDefault2);
		if (num != 0)
		{
			return num;
		}
		return CharacterOrders.GetValueOrDefault(left, 0).CompareTo(CharacterOrders.GetValueOrDefault(right, 0));
	}

	public UniTask ClearAsync()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (ClearCompletion != null)
		{
			return ClearCompletion.Task;
		}
		return ClearCoreAsync(ClearCompletion = new UniTaskCompletionSource());
	}

	[AsyncStateMachine(typeof(_003CClearCoreAsync_003Ed__29))]
	private UniTask ClearCoreAsync(UniTaskCompletionSource completion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearCoreAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.completion = completion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearCoreAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask DestroyAsync()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (DestroyCompletion != null)
		{
			return DestroyCompletion.Task;
		}
		IsDestroyed = true;
		return DestroyCoreAsync(DestroyCompletion = new UniTaskCompletionSource());
	}

	[AsyncStateMachine(typeof(_003CDestroyCoreAsync_003Ed__31))]
	private UniTask DestroyCoreAsync(UniTaskCompletionSource completion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyCoreAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.completion = completion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyCoreAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
