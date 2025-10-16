cmake_minimum_required(VERSION 3.14)
project(CppTests)
set(CMAKE_CXX_STANDARD 17)

include(FetchContent)
FetchContent_Declare(
  googletest
  URL https://github.com/google/googletest/archive/refs/heads/main.zip
)
FetchContent_MakeAvailable(googletest)
enable_testing()
add_executable(runTests tests.cpp)
target_link_libraries(runTests gtest_main)
include(GoogleTest)
gtest_discover_tests(runTests)
