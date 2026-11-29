using System;
using System.Collections;
using System.Collections.Generic;
using UnrealEngine.Extension;

public class Queue<T> : IEnumerable<T>, IEnumerable, IClearable
{
	private struct Enumerator(Queue<T> queue) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly int Version = queue.Version;

		private int Index = 0;

		private T Current = default;

		readonly T IEnumerator<T>.Current => Current;

		readonly object? IEnumerator.Current => Current;

		public bool MoveNext()
		{
			if (Version != queue.Version)
			{
				throw new InvalidOperationException("The queue was modified during foreach");
			}
			if (Index < queue.SizeInternal)
			{
				Current = queue.Get(Index++);
				return true;
			}
			return false;
		}

		public void Reset()
		{
			Index = 0;
		}

		public void Dispose()
		{
		}
	}

	private const int MINIMUM_GROW = 4;

	private const float THREE_QUARTER = 0.75f;

	private int Version;

	private T?[] DataArray;

	private readonly int DefaultCapacity;

	private int Head;

	private int Tail;

	private int SizeInternal;

	public int Size => SizeInternal;

	public T? Front
	{
		get
		{
			if (SizeInternal == 0)
			{
				Log.Instance.Error((ELogModule)16, (ELogAuthor)3, "队列为空", default(ReadOnlySpan<(string, object)>));
				return default;
			}
			return DataArray[Head];
		}
	}

	public bool Empty => SizeInternal == 0;

	public Queue(int capacity = 4)
	{
		DefaultCapacity = capacity;
		DataArray = new T[capacity];
	}

	public void Push(T element)
	{
		if (SizeInternal == DataArray.Length)
		{
			int num = DataArray.Length * 2;
			if (num < DataArray.Length + 4)
			{
				num = DataArray.Length + 4;
			}
			SetCapacity(num);
		}
		DataArray[Tail] = element;
		Tail = (Tail + 1) % DataArray.Length;
		SizeInternal++;
		Version++;
	}

	public T? Pop()
	{
		if (SizeInternal == 0)
		{
			Log.Instance.Error((ELogModule)16, (ELogAuthor)3, "队列为空", default(ReadOnlySpan<(string, object)>));
			return default;
		}
		T? result = DataArray[Head];
		DataArray[Head] = default;
		Head = (Head + 1) % DataArray.Length;
		SizeInternal--;
		Version++;
		int num = DataArray.Length;
		if (num > 4 && num > DefaultCapacity)
		{
			int num2 = num / 2;
			if (SizeInternal == num2)
			{
				int num3 = (int)((float)num * 0.75f);
				if (num3 > DefaultCapacity)
				{
					SetCapacity(num3);
				}
			}
		}
		return result;
	}

	public bool TryPop(out T? Result)
	{
		if (SizeInternal == 0)
		{
			Result = default;
			return false;
		}
		Result = DataArray[Head];
		DataArray[Head] = default;
		Head = (Head + 1) % DataArray.Length;
		SizeInternal--;
		Version++;
		int num = DataArray.Length;
		if (num > 4 && num > DefaultCapacity)
		{
			int num2 = num / 2;
			if (SizeInternal == num2)
			{
				int num3 = (int)((float)num * 0.75f);
				if (num3 > DefaultCapacity)
				{
					SetCapacity(num3);
				}
			}
		}
		return true;
	}

	public bool TryGetFront(out T? Result)
	{
		if (SizeInternal == 0)
		{
			Result = default;
			return false;
		}
		Result = DataArray[Head];
		return true;
	}

	public T? Get(int index)
	{
		if (SizeInternal == 0)
		{
			Log.Instance.Error((ELogModule)16, (ELogAuthor)14, "队列为空", default(ReadOnlySpan<(string, object)>));
			return default;
		}
		if (index < 0 || index >= SizeInternal)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("index", index);
			buffer[1] = ("size", SizeInternal);
			instance.Error((ELogModule)16, (ELogAuthor)14, "下标越界", buffer);
			return default;
		}
		return DataArray[(Head + index) % DataArray.Length];
	}

	private void SetCapacity(int capacity)
	{
		if (SizeInternal == 0)
		{
			DataArray = new T[capacity];
			Head = 0;
			Tail = 0;
			return;
		}
		int num = DataArray.Length;
		if (capacity < num)
		{
			if (Head == 0)
			{
				T[] array = new T[capacity];
				Array.Copy(DataArray, 0, array, 0, capacity);
				DataArray = array;
				Tail %= capacity;
				return;
			}
			int num2 = num - capacity;
			int num3 = num - num2;
			if (Head < Tail)
			{
				int num4 = 0;
				for (int i = num3; i < Tail; i++)
				{
					DataArray[num4++] = DataArray[i];
					DataArray[i] = default;
				}
				if (num3 <= Head)
				{
					Head = (Head + num2) % capacity;
				}
				int num5 = Tail - num3;
				if (num5 > 0)
				{
					Tail = num5 % capacity;
				}
				else
				{
					Tail %= capacity;
				}
				T[] array2 = new T[capacity];
				Array.Copy(DataArray, 0, array2, 0, capacity);
				DataArray = array2;
			}
			else if (Head >= Tail)
			{
				int num6 = num - Head;
				int num7 = capacity - num6;
				for (int j = 0; j < num6; j++)
				{
					DataArray[num7 + j] = DataArray[Head + j];
					DataArray[Head + j] = default;
				}
				T[] array3 = new T[capacity];
				Array.Copy(DataArray, 0, array3, 0, capacity);
				DataArray = array3;
				Head = num7;
			}
			return;
		}
		T[] array4 = new T[capacity];
		Array.Copy(DataArray, 0, array4, 0, DataArray.Length);
		DataArray = array4;
		if (Tail == 0)
		{
			Tail = SizeInternal;
		}
		else if (Head >= Tail)
		{
			int num8 = num - Head;
			int num9 = DataArray.Length - num8;
			for (int k = 0; k < num8; k++)
			{
				DataArray[num9 + k] = DataArray[Head + k];
				DataArray[Head + k] = default;
			}
			Head = num9;
		}
	}

	public void Clear()
	{
		Array.Clear(DataArray, 0, DataArray.Length);
		Head = 0;
		Tail = 0;
		SizeInternal = 0;
		Version++;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
