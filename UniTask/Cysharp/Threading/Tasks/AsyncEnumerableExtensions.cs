using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Cysharp.Threading.Tasks;

public static class AsyncEnumerableExtensions
{
	private sealed class AsyncEnumerableToUniTaskAsyncEnumerable<T> : IUniTaskAsyncEnumerable<T>
	{
		private sealed class Enumerator : IUniTaskAsyncEnumerator<T>, IUniTaskAsyncDisposable
		{
			private readonly IAsyncEnumerator<T> enumerator;

			public T Current => enumerator.Current;

			public Enumerator(IAsyncEnumerator<T> enumerator)
			{
				this.enumerator = enumerator;
			}

			public async UniTask DisposeAsync()
			{
				await enumerator.DisposeAsync();
			}

			public async UniTask<bool> MoveNextAsync()
			{
				return await enumerator.MoveNextAsync();
			}
		}

		private readonly IAsyncEnumerable<T> source;

		public AsyncEnumerableToUniTaskAsyncEnumerable(IAsyncEnumerable<T> source)
		{
			this.source = source;
		}

		public IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken))
		{
			return new Enumerator(source.GetAsyncEnumerator(cancellationToken));
		}
	}

	private sealed class UniTaskAsyncEnumerableToAsyncEnumerable<T> : IAsyncEnumerable<T>
	{
		private sealed class Enumerator : IAsyncEnumerator<T>, IAsyncDisposable
		{
			private readonly IUniTaskAsyncEnumerator<T> enumerator;

			public T Current => enumerator.Current;

			public Enumerator(IUniTaskAsyncEnumerator<T> enumerator)
			{
				this.enumerator = enumerator;
			}

			public ValueTask DisposeAsync()
			{
				return enumerator.DisposeAsync();
			}

			public ValueTask<bool> MoveNextAsync()
			{
				return enumerator.MoveNextAsync();
			}
		}

		private readonly IUniTaskAsyncEnumerable<T> source;

		public UniTaskAsyncEnumerableToAsyncEnumerable(IUniTaskAsyncEnumerable<T> source)
		{
			this.source = source;
		}

		public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken))
		{
			return new Enumerator(source.GetAsyncEnumerator(cancellationToken));
		}
	}

	public static IUniTaskAsyncEnumerable<T> AsUniTaskAsyncEnumerable<T>(this IAsyncEnumerable<T> source)
	{
		return new AsyncEnumerableToUniTaskAsyncEnumerable<T>(source);
	}

	public static IAsyncEnumerable<T> AsAsyncEnumerable<T>(this IUniTaskAsyncEnumerable<T> source)
	{
		return new UniTaskAsyncEnumerableToAsyncEnumerable<T>(source);
	}
}
