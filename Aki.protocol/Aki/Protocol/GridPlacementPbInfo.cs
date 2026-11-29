using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GridPlacementPbInfo : IMessage<GridPlacementPbInfo>, IMessage, IEquatable<GridPlacementPbInfo>, IDeepCloneable<GridPlacementPbInfo>, IBufferMessage
{
	private static readonly MessageParser<GridPlacementPbInfo> _parser = new MessageParser<GridPlacementPbInfo>((Func<GridPlacementPbInfo>)(() => new GridPlacementPbInfo()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ActorGuidFieldNumber = 1;

	private string actorGuid_ = "";

	public const int XFieldNumber = 2;

	private int x_;

	public const int YFieldNumber = 3;

	private int y_;

	public const int DirectionFieldNumber = 4;

	private static readonly GridPbDirection DirectionDefaultValue = GridPbDirection.GridForward;

	private GridPbDirection direction_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GridPlacementPbInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ActorGuid
	{
		get
		{
			return actorGuid_;
		}
		set
		{
			actorGuid_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int X
	{
		get
		{
			return x_;
		}
		set
		{
			x_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Y
	{
		get
		{
			return y_;
		}
		set
		{
			y_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridPbDirection Direction
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return direction_;
			}
			return DirectionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			direction_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDirection => (_hasBits0 & 1) != 0;

	public static GridPlacementPbInfo Create()
	{
		return new GridPlacementPbInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridPlacementPbInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridPlacementPbInfo(GridPlacementPbInfo other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		actorGuid_ = other.actorGuid_;
		x_ = other.x_;
		y_ = other.y_;
		direction_ = other.direction_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridPlacementPbInfo Clone()
	{
		return new GridPlacementPbInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDirection()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GridPlacementPbInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GridPlacementPbInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActorGuid != other.ActorGuid)
		{
			return false;
		}
		if (X != other.X)
		{
			return false;
		}
		if (Y != other.Y)
		{
			return false;
		}
		if (Direction != other.Direction)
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
		if (ActorGuid.Length != 0)
		{
			num ^= ActorGuid.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (HasDirection)
		{
			num ^= Direction.GetHashCode();
		}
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
		if (ActorGuid.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(ActorGuid);
		}
		if (X != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(X);
		}
		if (Y != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Y);
		}
		if (HasDirection)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Direction);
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
		if (ActorGuid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ActorGuid);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (HasDirection)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Direction);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GridPlacementPbInfo other)
	{
		if (other != null)
		{
			if (other.ActorGuid.Length != 0)
			{
				ActorGuid = other.ActorGuid;
			}
			if (other.X != 0)
			{
				X = other.X;
			}
			if (other.Y != 0)
			{
				Y = other.Y;
			}
			if (other.HasDirection)
			{
				Direction = other.Direction;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 10u:
				ActorGuid = input.ReadString();
				break;
			case 16u:
				X = input.ReadInt32();
				break;
			case 24u:
				Y = input.ReadInt32();
				break;
			case 32u:
				Direction = (GridPbDirection)input.ReadEnum();
				break;
			}
		}
	}
}
