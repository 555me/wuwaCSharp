using System;
using System.Collections.Generic;
using System.Text;

namespace Google.Protobuf.Reflection;

internal sealed class DescriptorPool
{
	private struct EnumValueByNameDescriptorKey : IEquatable<EnumValueByNameDescriptorKey>
	{
		private readonly string name;

		private readonly IDescriptor descriptor;

		internal EnumValueByNameDescriptorKey(EnumDescriptor descriptor, string valueName)
		{
			this.descriptor = descriptor;
			name = valueName;
		}

		public bool Equals(EnumValueByNameDescriptorKey other)
		{
			if (descriptor == other.descriptor)
			{
				return name == other.name;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is EnumValueByNameDescriptorKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (descriptor.GetHashCode() * 397) ^ ((name != null) ? name.GetHashCode() : 0);
		}
	}

	private readonly IDictionary<string, IDescriptor> descriptorsByName = new Dictionary<string, IDescriptor>();

	private readonly IDictionary<ObjectIntPair<IDescriptor>, FieldDescriptor> fieldsByNumber = new Dictionary<ObjectIntPair<IDescriptor>, FieldDescriptor>();

	private readonly IDictionary<ObjectIntPair<IDescriptor>, EnumValueDescriptor> enumValuesByNumber = new Dictionary<ObjectIntPair<IDescriptor>, EnumValueDescriptor>();

	private readonly IDictionary<EnumValueByNameDescriptorKey, EnumValueDescriptor> enumValuesByName = new Dictionary<EnumValueByNameDescriptorKey, EnumValueDescriptor>();

	private readonly HashSet<FileDescriptor> dependencies = new HashSet<FileDescriptor>();

	internal DescriptorPool(IEnumerable<FileDescriptor> dependencyFiles)
	{
		foreach (FileDescriptor dependencyFile in dependencyFiles)
		{
			dependencies.Add(dependencyFile);
			ImportPublicDependencies(dependencyFile);
		}
		foreach (FileDescriptor dependencyFile2 in dependencyFiles)
		{
			AddPackage(dependencyFile2.Package, dependencyFile2);
		}
	}

	private void ImportPublicDependencies(FileDescriptor file)
	{
		foreach (FileDescriptor publicDependency in file.PublicDependencies)
		{
			if (dependencies.Add(publicDependency))
			{
				ImportPublicDependencies(publicDependency);
			}
		}
	}

	internal T FindSymbol<T>(string fullName) where T : class
	{
		descriptorsByName.TryGetValue(fullName, out var value);
		if (value is T result)
		{
			return result;
		}
		foreach (FileDescriptor dependency in dependencies)
		{
			dependency.DescriptorPool.descriptorsByName.TryGetValue(fullName, out value);
			if (value is T result2)
			{
				return result2;
			}
		}
		return null;
	}

	internal void AddPackage(string fullName, FileDescriptor file)
	{
		int num = fullName.LastIndexOf('.');
		string text;
		if (num != -1)
		{
			AddPackage(fullName.Substring(0, num), file);
			text = fullName.Substring(num + 1);
		}
		else
		{
			text = fullName;
		}
		if (descriptorsByName.TryGetValue(fullName, out var value) && !(value is PackageDescriptor))
		{
			throw new DescriptorValidationException(file, "\"" + text + "\" is already defined (as something other than a package) in file \"" + value.File.Name + "\".");
		}
		descriptorsByName[fullName] = new PackageDescriptor(text, fullName, file);
	}

	internal void AddSymbol(IDescriptor descriptor)
	{
		ValidateSymbolName(descriptor);
		string fullName = descriptor.FullName;
		if (descriptorsByName.TryGetValue(fullName, out var value))
		{
			throw new DescriptorValidationException(descriptor, GetDescriptorAlreadyAddedExceptionMessage(descriptor, fullName, value));
		}
		descriptorsByName[fullName] = descriptor;
	}

	private static string GetDescriptorAlreadyAddedExceptionMessage(IDescriptor descriptor, string fullName, IDescriptor old)
	{
		int num = fullName.LastIndexOf('.');
		if (descriptor.File == old.File)
		{
			if (num != -1)
			{
				return "\"" + fullName.Substring(num + 1) + "\" is already defined in \"" + fullName.Substring(0, num) + "\".";
			}
			return fullName + " is already defined.";
		}
		return "\"" + fullName + "\" is already defined in file \"" + old.File.Name + "\".";
	}

	private static void ValidateSymbolName(IDescriptor descriptor)
	{
		if (descriptor.Name.Length == 0)
		{
			throw new DescriptorValidationException(descriptor, "Missing name.");
		}
		string name = descriptor.Name;
		if (!IsAsciiLetter(name[0]) && name[0] != '_')
		{
			ThrowInvalidSymbolNameException(descriptor);
		}
		for (int i = 1; i < name.Length; i++)
		{
			if (!IsAsciiLetter(name[i]) && !IsAsciiDigit(name[i]) && name[i] != '_')
			{
				ThrowInvalidSymbolNameException(descriptor);
			}
		}
		static bool IsAsciiDigit(char c)
		{
			return (uint)(c - 48) <= 9u;
		}
		static bool IsAsciiLetter(char c)
		{
			return (uint)((c | 0x20) - 97) <= 25u;
		}
		static void ThrowInvalidSymbolNameException(IDescriptor descriptor2)
		{
			throw new DescriptorValidationException(descriptor2, "\"" + descriptor2.Name + "\" is not a valid identifier.");
		}
	}

	internal FieldDescriptor FindFieldByNumber(MessageDescriptor messageDescriptor, int number)
	{
		fieldsByNumber.TryGetValue(new ObjectIntPair<IDescriptor>(messageDescriptor, number), out var value);
		return value;
	}

	internal EnumValueDescriptor FindEnumValueByNumber(EnumDescriptor enumDescriptor, int number)
	{
		enumValuesByNumber.TryGetValue(new ObjectIntPair<IDescriptor>(enumDescriptor, number), out var value);
		return value;
	}

	internal EnumValueDescriptor FindEnumValueByName(EnumDescriptor enumDescriptor, string name)
	{
		enumValuesByName.TryGetValue(new EnumValueByNameDescriptorKey(enumDescriptor, name), out var value);
		return value;
	}

	internal void AddFieldByNumber(FieldDescriptor field)
	{
		ObjectIntPair<IDescriptor> key = new ObjectIntPair<IDescriptor>(field.Proto.HasExtendee ? field.ExtendeeType : field.ContainingType, field.FieldNumber);
		if (fieldsByNumber.TryGetValue(key, out var value))
		{
			throw new DescriptorValidationException(field, "Field number " + field.FieldNumber + "has already been used in \"" + field.ContainingType.FullName + "\" by field \"" + value.Name + "\".");
		}
		fieldsByNumber[key] = field;
	}

	internal void AddEnumValue(EnumValueDescriptor enumValue)
	{
		ObjectIntPair<IDescriptor> key = new ObjectIntPair<IDescriptor>(enumValue.EnumDescriptor, enumValue.Number);
		if (!enumValuesByNumber.ContainsKey(key))
		{
			enumValuesByNumber[key] = enumValue;
		}
		EnumValueByNameDescriptorKey key2 = new EnumValueByNameDescriptorKey(enumValue.EnumDescriptor, enumValue.Name);
		if (enumValuesByName.TryGetValue(key2, out var value))
		{
			throw new DescriptorValidationException(enumValue, GetDescriptorAlreadyAddedExceptionMessage(enumValue, enumValue.FullName, value));
		}
		enumValuesByName[key2] = enumValue;
	}

	internal IDescriptor LookupSymbol(string name, IDescriptor relativeTo)
	{
		IDescriptor descriptor;
		if (name.StartsWith("."))
		{
			descriptor = FindSymbol<IDescriptor>(name.Substring(1));
		}
		else
		{
			int num = name.IndexOf('.');
			string value = ((num == -1) ? name : name.Substring(0, num));
			StringBuilder stringBuilder = new StringBuilder(relativeTo.FullName);
			while (true)
			{
				int num2 = stringBuilder.ToString().LastIndexOf('.');
				if (num2 == -1)
				{
					descriptor = FindSymbol<IDescriptor>(name);
					break;
				}
				stringBuilder.Length = num2 + 1;
				stringBuilder.Append(value);
				descriptor = FindSymbol<IDescriptor>(stringBuilder.ToString());
				if (descriptor != null)
				{
					if (num != -1)
					{
						stringBuilder.Length = num2 + 1;
						stringBuilder.Append(name);
						descriptor = FindSymbol<IDescriptor>(stringBuilder.ToString());
					}
					break;
				}
				stringBuilder.Length = num2;
			}
		}
		if (descriptor == null)
		{
			throw new DescriptorValidationException(relativeTo, "\"" + name + "\" is not defined.");
		}
		return descriptor;
	}
}
