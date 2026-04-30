# (C# 코딩) 그림판
## 개요
- C# 프로그래밍 학습
- 1줄 소개: 직선, 사각형, 원을 그릴 수 있는 간단한 그림판 프로그램
- 사용한 플랫폼:
	- C#, .NET Windows Forms, Visual Studio, GitHub
- 사용한 컨트롤:
	- Label, PictureBox, ComboBox, Button, Trackbar, GroupBox
- 사용한 기술과 구현한 기능:
	- Visual Studio를 이용하여 UI 디자인
	- PictureBox를 사용하여 그림판 캔버스 구현
	- Mouse 이벤트를 사용하여 도형 그리기 구현
	- ComboBox를 사용하여 색상 선택 기능 구현
	- Trackbar를 사용하여 선 굵기 조절 기능 구현
	- SaveFileDialog를 사용하여 파일 저장 기능 구현
    - OpenFileDialog를 사용하여 파일 열기 기능 구현
    - Zoom In, Zoom Out 버튼을 사용하여 캔버스 확대/축소 기능 구현
    - AdjustCanvasSize() 메서드를 사용하여 배경 이미지 크기에 맞게 캔버스 크기 조절 기능 구현
    - ApplyZoom() 메서드를 사용하여 캔버스 확대/축소 적용 기능 구현
    




## 실행 화면 (과제1)
- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-1.png)

- 구현한 내용 (위 그림 참조)
	- UI 구성: Label, PictureBox, ComboBox, Button, Trackbar, GroupBox를 사용하여 직관적인 인터페이스 구성
	- 도형 선택: ComboBox를 통해 사용자가 색상을 선택할 수 있도록 구성
	- 선 굵기 조절: Trackbar를 사용하여 선의 굵기를 조절할 수 있도록 구성
	- 파일 열기, 저장 버튼을 구성함




## 실행 화면 (과제2)
- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-2.png)

- 구현한 내용 (위 그림 참조)
	- Mouse 이벤트를 활용하여 PictureBox에 직선, 사각형, 원을 그릴 수 있도록 구현: GetRectangle이라는 함수를 만들고 마우스 이벤트 핸들러들을 이용하여 모든 도형을 시작과 끝점을 지정해 그릴 수 있도록 구현했다.
		- 함수는 다음과 같다
		- private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
            Math.Min(p1.X, p2.X),
            Math.Min(p1.Y, p2.Y),
            Math.Abs(p1.X - p2.X),
            Math.Abs(p1.Y - p2.Y)
            );
        }
	- 선택한 색상과 선 굵기를 적용하여 도형을 그릴 수 있도록 구현, 이떄 기본값 5, 최소값 1, 최대값 10으로 설정하였으며, 색상은 switch문을 이용하여 ComboBox에서 선택한 색상에 따라 도형의 색상을 변경할 수 있도록 구현했다.
		- 각각의 코드는 다음과 같다.
		- (색상)
        - private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbColor.SelectedIndex)
            {
                case 0: // Black 검정
                    currentColor = Color.Black;
                    break;
                case 1: // Red 빨강
                    currentColor = Color.Red;
                    break;
                case 2: // Blue 파랑
                    currentColor = Color.Blue;
                    break;
                case 3: // Green 녹색
                    currentColor = Color.Green;
                    break;
                default:
                    currentColor = Color.Black;
                    break;
            }
        }
        - (선 굵기)
        - private void trbLineWidth_ValueChanged(object sender, EventArgs e)
        {
            currentLineWidth = trbLineWidth.Value;
        }
        - (각각의 기본값들은 맨 윗줄에 변수로 지정되어있다.)




## 실행 화면 (과제3)
- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-3.png)
![실행화면](img/screenshot-4.png)
![실행화면](img/screenshot-5.png)

- 구현한 내용 (위 그림 참조)
    - 파일 저장 이벤트를 연결하기 위해 btnSaveFile.Click += btnSaveFile_Click;코드를 추가하여 btnSaveFile_Click 이벤트 핸들러를 연결하였다.
    - SaveFileDialog 사용하여 파일 저장 위치와 파일 이름을 사용자가 직접 선택할 수 있도록 했고 파일을 저장할 때 사용자가 png, jpg, bmp 형식 중 선택할 수 있도록 구현하였다.
    - switch문을 이용하여 선택한 파일 형식에 따라 ImageFormat형식이 바뀌도록 구현하였다.
    - 코드는 다음과 같다.
        -  private void btnSaveFile_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "그림 저장";
                saveDialog.Filter = "PNG 파일 (*.png)|*.png|JPEG 파일 (*.jpg)|*.jpg|BMP 파일 (*.bmp)|*.bmp";
                saveDialog.DefaultExt = "png";
                saveDialog.FilterIndex = 1;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat format = ImageFormat.Png;

                    switch (saveDialog.FilterIndex)
                    {
                        case 1:
                            format = ImageFormat.Png;
                            break;
                        case 2:
                            format = ImageFormat.Jpeg;
                            break;
                        case 3:
                            format = ImageFormat.Bmp;
                            break;
                    }

                    canvasBitmap.Save(saveDialog.FileName, format);

                    MessageBox.Show("그림이 저장되었습니다.", "저장 완료",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    




## 실행 화면 (과제4)
- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-7.png)
![실행화면](img/screenshot-6.png)
![실행화면](img/screenshot-8.png)
![실행화면](img/screenshot-9.png)

- 구현한 내용 (위 그림 참조)
    - 파일 열기 버튼을 누르면 원하는 사진을 선택하여 캔버스의 바탕이 되고 그 위에 그림까지 그릴 수 있도록 구현하였다.
    - 또한 AdjustCanvasSize()메서드를 이용하여 배경으로 선택한 사진이 클 경우 캔버스의 크기가 같이 조정되어 스크롤 바가 생기도록 구현하였다.
    - 또, ZoomIN, ZoomOut버튼을 만들어 사진의 크기를 확대 또는 축소할 수 있도록 구현하였다. 이때, 버튼을 구현하기 위해 ApplyZoom()이라는 이름의 함수를 새로 만들어 구현하였다.
        - 함수는 다음과 같다.
        -  private void ApplyZoom()
        {
            picCanvas.Width = (int)(canvasBitmap.Width * zoom);
            picCanvas.Height = (int)(canvasBitmap.Height * zoom);

            picCanvas.Invalidate();
        }