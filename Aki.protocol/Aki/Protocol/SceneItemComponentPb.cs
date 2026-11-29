using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneItemComponentPb : IMessage<SceneItemComponentPb>, IMessage, IEquatable<SceneItemComponentPb>, IDeepCloneable<SceneItemComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PosSenderFieldNumber = 1;

	private int posSender_;

	public const int BlackBoardsFieldNumber = 2;

	private static readonly FieldCodec<SceneItemBlackboardParam> _repeated_blackBoards_codec = FieldCodec.ForMessage<SceneItemBlackboardParam>(18u, SceneItemBlackboardParam.Parser);

	private readonly RepeatedField<SceneItemBlackboardParam> blackBoards_ = new RepeatedField<SceneItemBlackboardParam>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PosSender
	{
		get
		{
			return posSender_;
		}
		set
		{
			posSender_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneItemBlackboardParam> BlackBoards => blackBoards_;

	public static SceneItemComponentPb Create()
	{
		return new SceneItemComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemComponentPb(SceneItemComponentPb other)
		: this()
	{
		posSender_ = other.posSender_;
		blackBoards_ = other.blackBoards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemComponentPb Clone()
	{
		return new SceneItemComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PosSender != other.PosSender)
		{
			return false;
		}
		if (!blackBoards_.Equals(other.blackBoards_))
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
		if (PosSender != 0)
		{
			num ^= PosSender.GetHashCode();
		}
		num ^= ((object)blackBoards_).GetHashCode();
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
		if (PosSender != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PosSender);
		}
		blackBoards_.WriteTo(ref output, _repeated_blackBoards_codec);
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
		if (PosSender != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosSender);
		}
		num += blackBoards_.CalculateSize(_repeated_blackBoards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemComponentPb other)
	{
		if (other != null)
		{
			if (other.PosSender != 0)
			{
				PosSender = other.PosSender;
			}
			blackBoards_.Add((IEnumerable<SceneItemBlackboardParam>)other.blackBoards_);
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
			case 8u:
				PosSender = input.ReadInt32();
				break;
			case 18u:
				blackBoards_.AddEntriesFrom(ref input, _repeated_blackBoards_codec);
				break;
			}
		}
	}
}
