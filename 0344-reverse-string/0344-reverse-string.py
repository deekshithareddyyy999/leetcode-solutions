class Solution(object):
    def reverseString(self, s):
        reverse_str=[]
        for i in range(len(s)-1,-1,-1):
            reverse_str.append(s[i])
    
        s[:] = reverse_str


        