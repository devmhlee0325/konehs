# KoNEHS 결과지 출력 프로그램

국민환경보건기초조사의 검사 데이터를 대상자별 결과지로 만드는 Windows 프로그램입니다. Excel 자료를 등록하고, 결과지 양식을 설정한 뒤 미리보기·인쇄·PDF 저장을 진행합니다.

## 주요 기능

- 필요한 항목을 선택해 입력 양식을 만들고 Excel 검사 자료를 불러옵니다.
- 결과지에 표시할 물질·측정항목·안내 문구를 설정합니다.
- 대상자와 연령 구분에 맞는 결과지와 참고값을 확인합니다.
- 대상자를 검색해 결과지를 출력하고 항목별 기초통계를 조회합니다.

## 화면

검사 자료 등록

![검사 자료 등록](docs/source.png)

결과지 양식과 항목 설정

![결과지 양식과 항목 설정](docs/form.png)

대상자별 결과 조회와 PDF 저장

![대상자별 결과 조회와 PDF 저장](docs/output-list.png)

<details>
<summary>화면 더 보기</summary>

![자료 입력 양식](docs/form-download.png)

![K-HBM 결과지 서식](docs/khbm-form.png)

![K-HBM 메인](docs/khbm-main.png)

![K-HBM 결과 확인](docs/khbm-output.png)

![메인 화면](docs/main.png)

</details>

## 기술 스택

C# · WinForms · DevExpress XtraReports · GrapeCity Spread · SQLite

## 참고

같은 계열의 K-HBM 결과출력 프로그램 화면도 보관하고 있습니다. 이 저장소의 소스는 현재 작업 폴더에 있는 KoNEHS 버전입니다.
