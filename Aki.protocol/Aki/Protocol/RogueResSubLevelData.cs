using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResSubLevelData : IMessage<RogueResSubLevelData>, IMessage, IEquatable<RogueResSubLevelData>, IDeepCloneable<RogueResSubLevelData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LoadSubLevelsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_loadSubLevels_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> loadSubLevels_ = new RepeatedField<string>();

	public const int UnLoadSubLevelsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_unLoadSubLevels_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> unLoadSubLevels_ = new RepeatedField<string>();

	public const int XFieldNumber = 3;

	private float x_;

	public const int YFieldNumber = 4;

	private float y_;

	public const int ZFieldNumber = 5;

	private float z_;

	public const int AFieldNumber = 6;

	private float a_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> LoadSubLevels => loadSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> UnLoadSubLevels => unLoadSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float X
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
	public float Y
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
	public float Z
	{
		get
		{
			return z_;
		}
		set
		{
			z_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float A
	{
		get
		{
			return a_;
		}
		set
		{
			a_ = value;
		}
	}

	public static RogueResSubLevelData Create()
	{
		return new RogueResSubLevelData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResSubLevelData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResSubLevelData(RogueResSubLevelData other)
		: this()
	{
		loadSubLevels_ = other.loadSubLevels_.Clone();
		unLoadSubLevels_ = other.unLoadSubLevels_.Clone();
		x_ = other.x_;
		y_ = other.y_;
		z_ = other.z_;
		a_ = other.a_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResSubLevelData Clone()
	{
		return new RogueResSubLevelData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResSubLevelData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResSubLevelData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!loadSubLevels_.Equals(other.loadSubLevels_))
		{
			return false;
		}
		if (!unLoadSubLevels_.Equals(other.unLoadSubLevels_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(X, other.X))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Y, other.Y))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Z, other.Z))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(A, other.A))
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
		num ^= ((object)loadSubLevels_).GetHashCode();
		num ^= ((object)unLoadSubLevels_).GetHashCode();
		if (X != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(X);
		}
		if (Y != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Y);
		}
		if (Z != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Z);
		}
		if (A != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(A);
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
		loadSubLevels_.WriteTo(ref output, _repeated_loadSubLevels_codec);
		unLoadSubLevels_.WriteTo(ref output, _repeated_unLoadSubLevels_codec);
		if (X != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(X);
		}
		if (Y != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(Y);
		}
		if (Z != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(Z);
		}
		if (A != 0f)
		{
			output.WriteRawTag((byte)53);
			output.WriteFloat(A);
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
		num += loadSubLevels_.CalculateSize(_repeated_loadSubLevels_codec);
		num += unLoadSubLevels_.CalculateSize(_repeated_unLoadSubLevels_codec);
		if (X != 0f)
		{
			num += 5;
		}
		if (Y != 0f)
		{
			num += 5;
		}
		if (Z != 0f)
		{
			num += 5;
		}
		if (A != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResSubLevelData other)
	{
		if (other != null)
		{
			loadSubLevels_.Add((IEnumerable<string>)other.loadSubLevels_);
			unLoadSubLevels_.Add((IEnumerable<string>)other.unLoadSubLevels_);
			if (other.X != 0f)
			{
				X = other.X;
			}
			if (other.Y != 0f)
			{
				Y = other.Y;
			}
			if (other.Z != 0f)
			{
				Z = other.Z;
			}
			if (other.A != 0f)
			{
				A = other.A;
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
				loadSubLevels_.AddEntriesFrom(ref input, _repeated_loadSubLevels_codec);
				break;
			case 18u:
				unLoadSubLevels_.AddEntriesFrom(ref input, _repeated_unLoadSubLevels_codec);
				break;
			case 29u:
				X = input.ReadFloat();
				break;
			case 37u:
				Y = input.ReadFloat();
				break;
			case 45u:
				Z = input.ReadFloat();
				break;
			case 53u:
				A = input.ReadFloat();
				break;
			}
		}
	}
}
