<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" 
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<!-- задаем создание именно xml в такой кодировке и еще на новую строку переходить-->
	<xsl:output method="xml" encoding = "UTF-8" indent = "yes"/>

<!-- выполнение преобразований в новый xml -->
	<xsl:key 
		name="groups"
		match="/Pay/item/@name"
		use="." />
		<!--в группу отбирается только аттрибут name, и ключ аттрибут т.к. копируем все из аттрибута-->
		<xsl:key 
		name="groups2"
		match="/Pay/item"
		use="@name" />
	<!-- выбираем все содержимое элемента, но ключ аттрибут -->
	<xsl:template match="/">
		<xsl:element name="Employees">
		<!--<Employees>-->
		<xsl:variable name="names" select="/Pay/item[@name[generate-id(.) = generate-id(key('groups',.))]]" />
		<!--в переменные отбирается только самое первое встреченное значение для группировки-->
		<xsl:for-each select="$names">
			<Employee name="{@name}" surname="{@surname}">
				<!--<xsl:copy-of select="@name" /> или можно так отбирать аттрибуты в этом случае-->
				<xsl:variable name="amount" select="key('groups2',@name)" />
				<xsl:for-each select="$amount">
				<Salary amount="{@amount}" mount="{@mount}">
						<!--<xsl:copy-of select="key('groups2',@name)" />-->
				</Salary>
				</xsl:for-each>
				
			</Employee>
		</xsl:for-each>
		<!--</Employees>-->
		</xsl:element>
	</xsl:template>

	
	
	
	
	<!--	<xsl:element name="salary">
			<xsl:attribute name="amount">
				<xsl:value-of select="@amount" />
			</xsl:attribute>
			<xsl:attribute name="mount">
				<xsl:value-of select="@mount" />
			</xsl:attribute>
		</xsl:element>-->
	
	
	<!--222222222
	<xsl:template match="/Pay/item[generate-id( key('mk',@name) )]"> 
	<Employee name="{@name}" surname="{@surname}">
    <xsl:element name="salary">
			<xsl:attribute name="amount">
				<xsl:value-of select="@amount" />
			</xsl:attribute>
			<xsl:attribute name="mount">
				<xsl:value-of select="@mount" />
			</xsl:attribute>
		</xsl:element>
	 </Employee>
  </xsl:template>
  -->

	
	<xsl:template match="*|@*"> <!-- для всех тегов и атрибутов, которые не попали под прошлый match -->
    Hello World
  </xsl:template>


</xsl:stylesheet>

