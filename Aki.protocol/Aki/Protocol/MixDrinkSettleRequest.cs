using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MixDrinkSettleRequest)]
public sealed class MixDrinkSettleRequest : IMessage<MixDrinkSettleRequest>, IMessage, IEquatable<MixDrinkSettleRequest>, IDeepCloneable<MixDrinkSettleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RequireIdFieldNumber = 8;

	private int requireId_;

	public const int BaseDrinksFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_baseDrinks_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> baseDrinks_ = new RepeatedField<int>();

	public const int BatchingFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_batching_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> batching_ = new RepeatedField<int>();

	public const int OrnaFieldNumber = 5;

	private int orna_;

	public const int LikePointFieldNumber = 1;

	private int likePoint_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RequireId
	{
		get
		{
			return requireId_;
		}
		set
		{
			requireId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BaseDrinks => baseDrinks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Batching => batching_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Orna
	{
		get
		{
			return orna_;
		}
		set
		{
			orna_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LikePoint
	{
		get
		{
			return likePoint_;
		}
		set
		{
			likePoint_ = value;
		}
	}

	public static MixDrinkSettleRequest Create()
	{
		return new MixDrinkSettleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixDrinkSettleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixDrinkSettleRequest(MixDrinkSettleRequest other)
		: this()
	{
		requireId_ = other.requireId_;
		baseDrinks_ = other.baseDrinks_.Clone();
		batching_ = other.batching_.Clone();
		orna_ = other.orna_;
		likePoint_ = other.likePoint_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixDrinkSettleRequest Clone()
	{
		return new MixDrinkSettleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MixDrinkSettleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MixDrinkSettleRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RequireId != other.RequireId)
		{
			return false;
		}
		if (!baseDrinks_.Equals(other.baseDrinks_))
		{
			return false;
		}
		if (!batching_.Equals(other.batching_))
		{
			return false;
		}
		if (Orna != other.Orna)
		{
			return false;
		}
		if (LikePoint != other.LikePoint)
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
		if (RequireId != 0)
		{
			num ^= RequireId.GetHashCode();
		}
		num ^= ((object)baseDrinks_).GetHashCode();
		num ^= ((object)batching_).GetHashCode();
		if (Orna != 0)
		{
			num ^= Orna.GetHashCode();
		}
		if (LikePoint != 0)
		{
			num ^= LikePoint.GetHashCode();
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
		if (LikePoint != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LikePoint);
		}
		if (Orna != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Orna);
		}
		if (RequireId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RequireId);
		}
		batching_.WriteTo(ref output, _repeated_batching_codec);
		baseDrinks_.WriteTo(ref output, _repeated_baseDrinks_codec);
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
		if (RequireId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RequireId);
		}
		num += baseDrinks_.CalculateSize(_repeated_baseDrinks_codec);
		num += batching_.CalculateSize(_repeated_batching_codec);
		if (Orna != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Orna);
		}
		if (LikePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikePoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MixDrinkSettleRequest other)
	{
		if (other != null)
		{
			if (other.RequireId != 0)
			{
				RequireId = other.RequireId;
			}
			baseDrinks_.Add((IEnumerable<int>)other.baseDrinks_);
			batching_.Add((IEnumerable<int>)other.batching_);
			if (other.Orna != 0)
			{
				Orna = other.Orna;
			}
			if (other.LikePoint != 0)
			{
				LikePoint = other.LikePoint;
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
			case 8u:
				LikePoint = input.ReadInt32();
				break;
			case 40u:
				Orna = input.ReadInt32();
				break;
			case 64u:
				RequireId = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				batching_.AddEntriesFrom(ref input, _repeated_batching_codec);
				break;
			case 120u:
			case 122u:
				baseDrinks_.AddEntriesFrom(ref input, _repeated_baseDrinks_codec);
				break;
			}
		}
	}
}
