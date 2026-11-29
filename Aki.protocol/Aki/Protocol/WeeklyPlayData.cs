using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WeeklyPlayData : IMessage<WeeklyPlayData>, IMessage, IEquatable<WeeklyPlayData>, IDeepCloneable<WeeklyPlayData>, IBufferMessage
{
	public enum PlayDataOneofCase
	{
		None = 0,
		RogueWeeklyPlayData = 10000,
		FloroFarmPlayData = 10001
	}

	private static readonly MessageParser<WeeklyPlayData> _parser = new MessageParser<WeeklyPlayData>((Func<WeeklyPlayData>)(() => new WeeklyPlayData()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TypeFieldNumber = 2;

	private ActivityType type_;

	public const int RogueWeeklyPlayDataFieldNumber = 10000;

	public const int FloroFarmPlayDataFieldNumber = 10001;

	private object playData_;

	private PlayDataOneofCase playDataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WeeklyPlayData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyPlayData RogueWeeklyPlayData
	{
		get
		{
			if (playDataCase_ != PlayDataOneofCase.RogueWeeklyPlayData)
			{
				return null;
			}
			return (RogueWeeklyPlayData)playData_;
		}
		set
		{
			playData_ = value;
			playDataCase_ = ((value != null) ? PlayDataOneofCase.RogueWeeklyPlayData : PlayDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroFarmPlayData FloroFarmPlayData
	{
		get
		{
			if (playDataCase_ != PlayDataOneofCase.FloroFarmPlayData)
			{
				return null;
			}
			return (FloroFarmPlayData)playData_;
		}
		set
		{
			playData_ = value;
			playDataCase_ = ((value != null) ? PlayDataOneofCase.FloroFarmPlayData : PlayDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayDataOneofCase PlayDataCase => playDataCase_;

	public static WeeklyPlayData Create()
	{
		return new WeeklyPlayData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyPlayData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyPlayData(WeeklyPlayData other)
		: this()
	{
		id_ = other.id_;
		type_ = other.type_;
		switch (other.PlayDataCase)
		{
		case PlayDataOneofCase.RogueWeeklyPlayData:
			RogueWeeklyPlayData = other.RogueWeeklyPlayData.Clone();
			break;
		case PlayDataOneofCase.FloroFarmPlayData:
			FloroFarmPlayData = other.FloroFarmPlayData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyPlayData Clone()
	{
		return new WeeklyPlayData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlayData()
	{
		playDataCase_ = PlayDataOneofCase.None;
		playData_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeeklyPlayData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeeklyPlayData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(RogueWeeklyPlayData, other.RogueWeeklyPlayData))
		{
			return false;
		}
		if (!object.Equals(FloroFarmPlayData, other.FloroFarmPlayData))
		{
			return false;
		}
		if (PlayDataCase != other.PlayDataCase)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Type != ActivityType.Parkour)
		{
			num ^= Type.GetHashCode();
		}
		if (playDataCase_ == PlayDataOneofCase.RogueWeeklyPlayData)
		{
			num ^= RogueWeeklyPlayData.GetHashCode();
		}
		if (playDataCase_ == PlayDataOneofCase.FloroFarmPlayData)
		{
			num ^= FloroFarmPlayData.GetHashCode();
		}
		num ^= (int)playDataCase_;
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Type != ActivityType.Parkour)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (playDataCase_ == PlayDataOneofCase.RogueWeeklyPlayData)
		{
			output.WriteRawTag((byte)130, (byte)241, (byte)4);
			output.WriteMessage((IMessage)(object)RogueWeeklyPlayData);
		}
		if (playDataCase_ == PlayDataOneofCase.FloroFarmPlayData)
		{
			output.WriteRawTag((byte)138, (byte)241, (byte)4);
			output.WriteMessage((IMessage)(object)FloroFarmPlayData);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Type != ActivityType.Parkour)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (playDataCase_ == PlayDataOneofCase.RogueWeeklyPlayData)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWeeklyPlayData);
		}
		if (playDataCase_ == PlayDataOneofCase.FloroFarmPlayData)
		{
			num += 3 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FloroFarmPlayData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeeklyPlayData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.Type != ActivityType.Parkour)
		{
			Type = other.Type;
		}
		switch (other.PlayDataCase)
		{
		case PlayDataOneofCase.RogueWeeklyPlayData:
			if (RogueWeeklyPlayData == null)
			{
				RogueWeeklyPlayData = new RogueWeeklyPlayData();
			}
			RogueWeeklyPlayData.MergeFrom(other.RogueWeeklyPlayData);
			break;
		case PlayDataOneofCase.FloroFarmPlayData:
			if (FloroFarmPlayData == null)
			{
				FloroFarmPlayData = new FloroFarmPlayData();
			}
			FloroFarmPlayData.MergeFrom(other.FloroFarmPlayData);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				Type = (ActivityType)input.ReadEnum();
				break;
			case 80002u:
			{
				RogueWeeklyPlayData rogueWeeklyPlayData = new RogueWeeklyPlayData();
				if (playDataCase_ == PlayDataOneofCase.RogueWeeklyPlayData)
				{
					rogueWeeklyPlayData.MergeFrom(RogueWeeklyPlayData);
				}
				input.ReadMessage((IMessage)(object)rogueWeeklyPlayData);
				RogueWeeklyPlayData = rogueWeeklyPlayData;
				break;
			}
			case 80010u:
			{
				FloroFarmPlayData floroFarmPlayData = new FloroFarmPlayData();
				if (playDataCase_ == PlayDataOneofCase.FloroFarmPlayData)
				{
					floroFarmPlayData.MergeFrom(FloroFarmPlayData);
				}
				input.ReadMessage((IMessage)(object)floroFarmPlayData);
				FloroFarmPlayData = floroFarmPlayData;
				break;
			}
			}
		}
	}
}
