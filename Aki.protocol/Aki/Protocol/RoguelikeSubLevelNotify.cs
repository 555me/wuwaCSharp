using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeSubLevelNotify)]
public sealed class RoguelikeSubLevelNotify : IMessage<RoguelikeSubLevelNotify>, IMessage, IEquatable<RoguelikeSubLevelNotify>, IDeepCloneable<RoguelikeSubLevelNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LoadSubLevelFieldNumber = 9;

	private string loadSubLevel_ = "";

	public const int UnLoadSubLevelFieldNumber = 10;

	private string unLoadSubLevel_ = "";

	public const int XFieldNumber = 5;

	private float x_;

	public const int YFieldNumber = 12;

	private float y_;

	public const int ZFieldNumber = 14;

	private float z_;

	public const int AFieldNumber = 2;

	private float a_;

	public const int LoadSubLevelsFieldNumber = 15;

	private static readonly FieldCodec<string> _repeated_loadSubLevels_codec = FieldCodec.ForString(122u);

	private readonly RepeatedField<string> loadSubLevels_ = new RepeatedField<string>();

	public const int UnLoadSubLevelsFieldNumber = 11;

	private static readonly FieldCodec<string> _repeated_unLoadSubLevels_codec = FieldCodec.ForString(90u);

	private readonly RepeatedField<string> unLoadSubLevels_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LoadSubLevel
	{
		get
		{
			return loadSubLevel_;
		}
		set
		{
			loadSubLevel_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string UnLoadSubLevel
	{
		get
		{
			return unLoadSubLevel_;
		}
		set
		{
			unLoadSubLevel_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> LoadSubLevels => loadSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> UnLoadSubLevels => unLoadSubLevels_;

	public static RoguelikeSubLevelNotify Create()
	{
		return new RoguelikeSubLevelNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeSubLevelNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeSubLevelNotify(RoguelikeSubLevelNotify other)
		: this()
	{
		loadSubLevel_ = other.loadSubLevel_;
		unLoadSubLevel_ = other.unLoadSubLevel_;
		x_ = other.x_;
		y_ = other.y_;
		z_ = other.z_;
		a_ = other.a_;
		loadSubLevels_ = other.loadSubLevels_.Clone();
		unLoadSubLevels_ = other.unLoadSubLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeSubLevelNotify Clone()
	{
		return new RoguelikeSubLevelNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeSubLevelNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeSubLevelNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LoadSubLevel != other.LoadSubLevel)
		{
			return false;
		}
		if (UnLoadSubLevel != other.UnLoadSubLevel)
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
		if (!loadSubLevels_.Equals(other.loadSubLevels_))
		{
			return false;
		}
		if (!unLoadSubLevels_.Equals(other.unLoadSubLevels_))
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
		if (LoadSubLevel.Length != 0)
		{
			num ^= LoadSubLevel.GetHashCode();
		}
		if (UnLoadSubLevel.Length != 0)
		{
			num ^= UnLoadSubLevel.GetHashCode();
		}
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
		num ^= ((object)loadSubLevels_).GetHashCode();
		num ^= ((object)unLoadSubLevels_).GetHashCode();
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
		if (A != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(A);
		}
		if (X != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(X);
		}
		if (LoadSubLevel.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(LoadSubLevel);
		}
		if (UnLoadSubLevel.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(UnLoadSubLevel);
		}
		unLoadSubLevels_.WriteTo(ref output, _repeated_unLoadSubLevels_codec);
		if (Y != 0f)
		{
			output.WriteRawTag((byte)101);
			output.WriteFloat(Y);
		}
		if (Z != 0f)
		{
			output.WriteRawTag((byte)117);
			output.WriteFloat(Z);
		}
		loadSubLevels_.WriteTo(ref output, _repeated_loadSubLevels_codec);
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
		if (LoadSubLevel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoadSubLevel);
		}
		if (UnLoadSubLevel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnLoadSubLevel);
		}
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
		num += loadSubLevels_.CalculateSize(_repeated_loadSubLevels_codec);
		num += unLoadSubLevels_.CalculateSize(_repeated_unLoadSubLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeSubLevelNotify other)
	{
		if (other != null)
		{
			if (other.LoadSubLevel.Length != 0)
			{
				LoadSubLevel = other.LoadSubLevel;
			}
			if (other.UnLoadSubLevel.Length != 0)
			{
				UnLoadSubLevel = other.UnLoadSubLevel;
			}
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
			loadSubLevels_.Add((IEnumerable<string>)other.loadSubLevels_);
			unLoadSubLevels_.Add((IEnumerable<string>)other.unLoadSubLevels_);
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
			case 21u:
				A = input.ReadFloat();
				break;
			case 45u:
				X = input.ReadFloat();
				break;
			case 74u:
				LoadSubLevel = input.ReadString();
				break;
			case 82u:
				UnLoadSubLevel = input.ReadString();
				break;
			case 90u:
				unLoadSubLevels_.AddEntriesFrom(ref input, _repeated_unLoadSubLevels_codec);
				break;
			case 101u:
				Y = input.ReadFloat();
				break;
			case 117u:
				Z = input.ReadFloat();
				break;
			case 122u:
				loadSubLevels_.AddEntriesFrom(ref input, _repeated_loadSubLevels_codec);
				break;
			}
		}
	}
}
