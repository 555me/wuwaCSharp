using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballLevelData : IMessage<PinballLevelData>, IMessage, IEquatable<PinballLevelData>, IDeepCloneable<PinballLevelData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		NormalLevel = 2,
		CowLevel = 3,
		TowerLevel = 4,
		DailyLevel = 5
	}

	private static readonly MessageParser<PinballLevelData> _parser = new MessageParser<PinballLevelData>((Func<PinballLevelData>)(() => new PinballLevelData()));

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int NormalLevelFieldNumber = 2;

	public const int CowLevelFieldNumber = 3;

	public const int TowerLevelFieldNumber = 4;

	public const int DailyLevelFieldNumber = 5;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PinballLevelData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalLevel NormalLevel
	{
		get
		{
			if (dataCase_ != DataOneofCase.NormalLevel)
			{
				return null;
			}
			return (NormalLevel)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NormalLevel : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CowLevel CowLevel
	{
		get
		{
			if (dataCase_ != DataOneofCase.CowLevel)
			{
				return null;
			}
			return (CowLevel)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CowLevel : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerLevel TowerLevel
	{
		get
		{
			if (dataCase_ != DataOneofCase.TowerLevel)
			{
				return null;
			}
			return (TowerLevel)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TowerLevel : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyLevel DailyLevel
	{
		get
		{
			if (dataCase_ != DataOneofCase.DailyLevel)
			{
				return null;
			}
			return (DailyLevel)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DailyLevel : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static PinballLevelData Create()
	{
		return new PinballLevelData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballLevelData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballLevelData(PinballLevelData other)
		: this()
	{
		configId_ = other.configId_;
		switch (other.DataCase)
		{
		case DataOneofCase.NormalLevel:
			NormalLevel = other.NormalLevel.Clone();
			break;
		case DataOneofCase.CowLevel:
			CowLevel = other.CowLevel.Clone();
			break;
		case DataOneofCase.TowerLevel:
			TowerLevel = other.TowerLevel.Clone();
			break;
		case DataOneofCase.DailyLevel:
			DailyLevel = other.DailyLevel.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballLevelData Clone()
	{
		return new PinballLevelData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballLevelData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballLevelData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (!object.Equals(NormalLevel, other.NormalLevel))
		{
			return false;
		}
		if (!object.Equals(CowLevel, other.CowLevel))
		{
			return false;
		}
		if (!object.Equals(TowerLevel, other.TowerLevel))
		{
			return false;
		}
		if (!object.Equals(DailyLevel, other.DailyLevel))
		{
			return false;
		}
		if (DataCase != other.DataCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NormalLevel)
		{
			num ^= NormalLevel.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CowLevel)
		{
			num ^= CowLevel.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TowerLevel)
		{
			num ^= TowerLevel.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DailyLevel)
		{
			num ^= DailyLevel.GetHashCode();
		}
		num ^= (int)dataCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (dataCase_ == DataOneofCase.NormalLevel)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)NormalLevel);
		}
		if (dataCase_ == DataOneofCase.CowLevel)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CowLevel);
		}
		if (dataCase_ == DataOneofCase.TowerLevel)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TowerLevel);
		}
		if (dataCase_ == DataOneofCase.DailyLevel)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)DailyLevel);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (dataCase_ == DataOneofCase.NormalLevel)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NormalLevel);
		}
		if (dataCase_ == DataOneofCase.CowLevel)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CowLevel);
		}
		if (dataCase_ == DataOneofCase.TowerLevel)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TowerLevel);
		}
		if (dataCase_ == DataOneofCase.DailyLevel)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DailyLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballLevelData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.NormalLevel:
			if (NormalLevel == null)
			{
				NormalLevel = new NormalLevel();
			}
			NormalLevel.MergeFrom(other.NormalLevel);
			break;
		case DataOneofCase.CowLevel:
			if (CowLevel == null)
			{
				CowLevel = new CowLevel();
			}
			CowLevel.MergeFrom(other.CowLevel);
			break;
		case DataOneofCase.TowerLevel:
			if (TowerLevel == null)
			{
				TowerLevel = new TowerLevel();
			}
			TowerLevel.MergeFrom(other.TowerLevel);
			break;
		case DataOneofCase.DailyLevel:
			if (DailyLevel == null)
			{
				DailyLevel = new DailyLevel();
			}
			DailyLevel.MergeFrom(other.DailyLevel);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				ConfigId = input.ReadInt32();
				break;
			case 18u:
			{
				NormalLevel normalLevel = new NormalLevel();
				if (dataCase_ == DataOneofCase.NormalLevel)
				{
					normalLevel.MergeFrom(NormalLevel);
				}
				input.ReadMessage((IMessage)(object)normalLevel);
				NormalLevel = normalLevel;
				break;
			}
			case 26u:
			{
				CowLevel cowLevel = new CowLevel();
				if (dataCase_ == DataOneofCase.CowLevel)
				{
					cowLevel.MergeFrom(CowLevel);
				}
				input.ReadMessage((IMessage)(object)cowLevel);
				CowLevel = cowLevel;
				break;
			}
			case 34u:
			{
				TowerLevel towerLevel = new TowerLevel();
				if (dataCase_ == DataOneofCase.TowerLevel)
				{
					towerLevel.MergeFrom(TowerLevel);
				}
				input.ReadMessage((IMessage)(object)towerLevel);
				TowerLevel = towerLevel;
				break;
			}
			case 42u:
			{
				DailyLevel dailyLevel = new DailyLevel();
				if (dataCase_ == DataOneofCase.DailyLevel)
				{
					dailyLevel.MergeFrom(DailyLevel);
				}
				input.ReadMessage((IMessage)(object)dailyLevel);
				DailyLevel = dailyLevel;
				break;
			}
			}
		}
	}
}
