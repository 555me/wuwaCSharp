using System;
using UnrealEngine.Extension;

public class Deque<T> : IClearable
{
	private const int MINIMUM_GROW = 4;

	private const float THREE_QUARTER = 0.75f;

	private T[] DataArray;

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
				Log.Instance.Error((ELogModule)16, (ELogAuthor)14, "队列为空", default(ReadOnlySpan<(string, object)>));
				return default;
			}
			return DataArray[Head];
		}
	}

	public T? Rear
	{
		get
		{
			if (SizeInternal == 0)
			{
				Log.Instance.Error((ELogModule)16, (ELogAuthor)14, "队列为空", default(ReadOnlySpan<(string, object)>));
				return default;
			}
			int num = (Tail - 1 + DataArray.Length) % DataArray.Length;
			return DataArray[num];
		}
	}

	public bool Empty => SizeInternal == 0;

	public Deque(int capacity = 4)
	{
		DefaultCapacity = capacity;
		DataArray = new T[capacity];
	}

	public void Clone(Deque<T> origin)
	{
		Clear();
		DataArray = new T[origin.DataArray.Length];
		for (int i = 0; i < origin.Size; i++)
		{
			T val = origin.DataArray[(origin.Head + i) % origin.DataArray.Length];
			DataArray[i] = val;
		}
		SizeInternal = origin.Size;
		Tail = ((DataArray.Length != 0) ? (SizeInternal % DataArray.Length) : 0);
	}

	public void AddFront(T element)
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
		int num2 = (Head - 1 + DataArray.Length) % DataArray.Length;
		DataArray[num2] = element;
		Head = num2;
		SizeInternal++;
	}

	public void AddRear(T element)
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
	}

	public T? RemoveFront()
	{
		if (SizeInternal == 0)
		{
			Log.Instance.Error((ELogModule)16, (ELogAuthor)3, "队列为空", default(ReadOnlySpan<(string, object)>));
			return default;
		}
		T result = DataArray[Head];
		DataArray[Head] = default;
		Head = (Head + 1) % DataArray.Length;
		SizeInternal--;
		int num = DataArray.Length;
		if (num > 4 && num > DefaultCapacity)
		{
			int num2 = (int)Math.Floor((double)num / 2.0);
			if (SizeInternal == num2)
			{
				int num3 = (int)Math.Floor((float)num * 0.75f);
				if (num3 > DefaultCapacity)
				{
					SetCapacity(num3);
				}
			}
		}
		return result;
	}

	public T? RemoveRear()
	{
		if (SizeInternal == 0)
		{
			Log.Instance.Error((ELogModule)16, (ELogAuthor)14, "队列为空", default(ReadOnlySpan<(string, object)>));
			return default;
		}
		int num = (Tail - 1 + DataArray.Length) % DataArray.Length;
		T result = DataArray[num];
		DataArray[num] = default;
		Tail = num;
		SizeInternal--;
		int num2 = DataArray.Length;
		if (num2 > 4 && num2 > DefaultCapacity)
		{
			int num3 = (int)Math.Floor((double)num2 / 2.0);
			if (SizeInternal == num3)
			{
				int num4 = (int)Math.Floor((float)num2 * 0.75f);
				if (num4 > DefaultCapacity)
				{
					SetCapacity(num4);
				}
			}
		}
		return result;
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
			Array.Resize(ref DataArray, capacity);
			Head = 0;
			Tail = 0;
			return;
		}
		int num = DataArray.Length;
		if (capacity < num)
		{
			if (Head == 0)
			{
				Array.Resize(ref DataArray, capacity);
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
				Array.Resize(ref DataArray, capacity);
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
				Array.Resize(ref DataArray, capacity);
				Head = num7;
			}
			return;
		}
		Array.Resize(ref DataArray, capacity);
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
		Array.Resize(ref DataArray, 0);
		Head = 0;
		Tail = 0;
		SizeInternal = 0;
	}
}
