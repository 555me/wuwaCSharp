using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlNormalBagItemInfo : IMessage<DangoBrawlNormalBagItemInfo>, IMessage, IEquatable<DangoBrawlNormalBagItemInfo>, IDeepCloneable<DangoBrawlNormalBagItemInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlNormalBagItemInfo> _parser = new MessageParser<DangoBrawlNormalBagItemInfo>((Func<DangoBrawlNormalBagItemInfo>)(() => new DangoBrawlNormalBagItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InstFieldNumber = 1;

	private DangoBrawlBaseItemInfo inst_;

	public const int XFieldNumber = 2;

	private int x_;

	public const int YFieldNumber = 3;

	private int y_;

	public const int RotationFieldNumber = 4;

	private int rotation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlNormalBagItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBaseItemInfo Inst
	{
		get
		{
			return inst_;
		}
		set
		{
			inst_ = value;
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
	public int Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	public static DangoBrawlNormalBagItemInfo Create()
	{
		return new DangoBrawlNormalBagItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlNormalBagItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlNormalBagItemInfo(DangoBrawlNormalBagItemInfo other)
		: this()
	{
		inst_ = ((other.inst_ != null) ? other.inst_.Clone() : null);
		x_ = other.x_;
		y_ = other.y_;
		rotation_ = other.rotation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlNormalBagItemInfo Clone()
	{
		return new DangoBrawlNormalBagItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlNormalBagItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlNormalBagItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Inst, other.Inst))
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
		if (Rotation != other.Rotation)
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
		if (inst_ != null)
		{
			num ^= Inst.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (Rotation != 0)
		{
			num ^= Rotation.GetHashCode();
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
		if (inst_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Inst);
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
		if (Rotation != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Rotation);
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
		if (inst_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Inst);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (Rotation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rotation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlNormalBagItemInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.inst_ != null)
		{
			if (inst_ == null)
			{
				Inst = new DangoBrawlBaseItemInfo();
			}
			Inst.MergeFrom(other.Inst);
		}
		if (other.X != 0)
		{
			X = other.X;
		}
		if (other.Y != 0)
		{
			Y = other.Y;
		}
		if (other.Rotation != 0)
		{
			Rotation = other.Rotation;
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
			case 10u:
				if (inst_ == null)
				{
					Inst = new DangoBrawlBaseItemInfo();
				}
				input.ReadMessage((IMessage)(object)Inst);
				break;
			case 16u:
				X = input.ReadInt32();
				break;
			case 24u:
				Y = input.ReadInt32();
				break;
			case 32u:
				Rotation = input.ReadInt32();
				break;
			}
		}
	}
}
