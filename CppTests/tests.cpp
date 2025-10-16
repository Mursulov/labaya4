#include <gtest/gtest.h>
TEST(MathTest, Add) { EXPECT_EQ(2 + 2, 4); }
TEST(StringTest, Length) { EXPECT_EQ(std::string("abc").size(), 3u); }
