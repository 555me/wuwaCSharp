using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueBlessGroupSelectNotify)]
public sealed class RoverRogueBlessGroupSelectNotify : IMessage<RoverRogueBlessGroupSelectNotify>, IMessage, IEquatable<RoverRogueBlessGroupSelectNotify>, IDeepCloneable<RoverRogueBlessGroupSelectNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BlessGroupDataFieldNumber = 11;

	private static readonly FieldCodec<RoverRogueBlessGroupData> _repeated_blessGroupData_codec = FieldCodec.ForMessage<RoverRogueBlessGroupData>(90u, RoverRogueBlessGroupData.Parser);

	private readonly RepeatedField<RoverRogueBlessGroupData> blessGroupData_ = new RepeatedField<RoverRogueBlessGroupData>();

	public const int IsTokenFieldNumber = 4;

	private bool isToken_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueBlessGroupData> BlessGroupData => blessGroupData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsToken
	{
		get
		{
			return isToken_;
		}
		set
		{
			isToken_ = value;
		}
	}

	public static RoverRogueBlessGroupSelectNotify Create()
	{
		return new RoverRogueBlessGroupSelectNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueBlessGroupSelectNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueBlessGroupSelectNotify(RoverRogueBlessGroupSelectNotify other)
		: this()
	{
		blessGroupData_ = other.blessGroupData_.Clone();
		isToken_ = other.isToken_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueBlessGroupSelectNotify Clone()
	{
		return new RoverRogueBlessGroupSelectNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueBlessGroupSelectNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueBlessGroupSelectNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!blessGroupData_.Equals(other.blessGroupData_))
		{
			return false;
		}
		if (IsToken != other.IsToken)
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
		num ^= ((object)blessGroupData_).GetHashCode();
		if (IsToken)
		{
			num ^= IsToken.GetHashCode();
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
		if (IsToken)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsToken);
		}
		blessGroupData_.WriteTo(ref output, _repeated_blessGroupData_codec);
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
		num += blessGroupData_.CalculateSize(_repeated_blessGroupData_codec);
		if (IsToken)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueBlessGroupSelectNotify other)
	{
		if (other != null)
		{
			blessGroupData_.Add((IEnumerable<RoverRogueBlessGroupData>)other.blessGroupData_);
			if (other.IsToken)
			{
				IsToken = other.IsToken;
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
			case 32u:
				IsToken = input.ReadBool();
				break;
			case 90u:
				blessGroupData_.AddEntriesFrom(ref input, _repeated_blessGroupData_codec);
				break;
			}
		}
	}
}
