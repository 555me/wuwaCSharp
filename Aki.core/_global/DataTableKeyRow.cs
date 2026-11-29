using System;

public class DataTableKeyRow<T>
{
	private string _key;

	private T _value;

	public string Key
	{
		get
		{
			return _key;
		}
		set
		{
			_key = value;
		}
	}

	public T Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public object this[int index]
	{
		get
		{
			return index switch
			{
				0 => (object)Key, 
				1 => Value, 
				_ => throw new IndexOutOfRangeException(), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				Key = (string)value;
				break;
			case 1:
				Value = (T)value;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	public DataTableKeyRow()
	{
		_key = null;
		_value = default;
	}

	public DataTableKeyRow(string key, T value)
	{
		_key = key;
		_value = value;
	}
}
