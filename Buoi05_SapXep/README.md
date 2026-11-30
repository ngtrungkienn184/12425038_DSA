*Xác định input, output:
- Input: + 1 mảng số nguyên nums
	 + độ dài n tm 1 <= n <= 5*10^4
	 + mỗi phần tử nằm trong khoảng -5*10^4 <= i <= 5*10^4
- Output: mảng số nguyên nums đã dc sắp xếp

*Xác định giải thuật:
- sử dụng selection sort:
+ lặp qua từng vị trị i từ 0 đến n - 2
+ đặt minIndex = i
+ duyệt từ j = i + 1 đến n - 1 để tìm chỉ số của phần tử nhỏ nhất trong đoạn chưa sắp xếp
+ nếu minIndex != i, đổi chỗ nums[i] và nums[minIndex] để đưa giá trị nhỏ nhất về đúng vị trí i
- Thời gian: O(n^2)

*Mã giải:
Hàm SelectionSort(nums):
    n = độ dài của nums
    Với i từ 0 đến n - 2:
        minIndex = i
        Với j từ i + 1 đến n - 1:
            Nếu nums[j] < nums[minIndex]:
                minIndex = j
        Nếu minIndex != i:
            Đổi chỗ nums[i] và nums[minIndex]
    Trả về nums

*Demo:
Xét mảng đầu vào gồm 5 phần tử: nums = [64, 25, 12, 22, 11]
Lượt i = 0 (tìm nhỏ nhất trong [64, 25, 12, 22, 11])
Nhỏ nhất là 11 tại chỉ số 4.
Đổi chỗ 64 và 11  [11, 25, 12, 22, 64].Lượt i = 1 (tìm nhỏ nhất trong [25, 12, 22, 64])
Nhỏ nhất là 12 tại chỉ số 2.Đổi chỗ 25 và 12  [11, 12, 25, 22, 64]
Lượt i = 2 (tìm nhỏ nhất trong [25, 22, 64])
Nhỏ nhất là 22 tại chỉ số 3
Đổi chỗ 25 và 22 $ [11, 12, 22, 25, 64].Lượt i = 3 (tìm nhỏ nhất trong [25, 64])
Nhỏ nhất là 25 tại chỉ số 3 (minIndex == i), không cần đổi chỗ [11, 12, 22, 25, 64]
Output nhận được: [11, 12, 22, 25, 64]