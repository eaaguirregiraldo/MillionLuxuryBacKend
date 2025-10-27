#!/bin/bash

# Install .NET 8 SDK on macOS

echo "╔════════════════════════════════════════╗"
echo "║  Installing .NET 8 SDK on macOS       ║"
echo "╚════════════════════════════════════════╝"

# Check if Homebrew is installed
if ! command -v brew &> /dev/null; then
    echo "❌ Homebrew is not installed."
    echo "Please install Homebrew first: https://brew.sh"
    exit 1
fi

echo ""
echo "📦 Installing .NET 8 SDK via Homebrew..."
brew install dotnet-sdk@8

echo ""
echo "✅ .NET 8 SDK installed successfully!"

echo ""
echo "🔍 Verifying installation..."
dotnet --version

echo ""
echo "╔════════════════════════════════════════╗"
echo "║  .NET 8 is ready to use!              ║"
echo "╚════════════════════════════════════════╝"

echo ""
echo "Next steps:"
echo "1. Verify MongoDB is running: brew services list"
echo "2. Run the seeder:"
echo "   cd /Users/eaaguirregiraldo/MillionLuxuryBackend"
echo "   dotnet run --project src/MillionLuxury.Seeder/MillionLuxury.Seeder.csproj"
